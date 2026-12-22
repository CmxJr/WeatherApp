using System.Globalization;
using System.Text.Json;

namespace WeatherAppTutorial;

public partial class ComparePage : ContentPage
{
    // Paths for local JSON files stored in the app's private data folder
    private readonly string _cacheFile = Path.Combine(FileSystem.Current.AppDataDirectory, "compare_cache.json");
    private readonly string _favoritesFile = Path.Combine(FileSystem.Current.AppDataDirectory, "favourites.json");

    public ComparePage()
    {
        InitializeComponent();
    }

    // Runs every time the page appears (including when returning from Favorites)
    protected override async void OnAppearing()
    {
        base.OnAppearing();

        // Update the top card with the current location's saved weather
        LoadBaseCity();

        // Read the saved favorite cities
        List<CityLocation> favorites = LoadFavoriteCities();

        // Show the empty message if the user has no favorite cities yet
        if (favorites.Count == 0)
        {
            ShowEmptyState();
            return;
        }

        // Show the comparison layout
        ShowFavoritesState();

        // Load cached cards first to avoid unnecessary API calls
        bool loadedFromCache = LoadCacheFromFile();
        bool listChanged = HasFavoritesChanged(favorites);

        // Fetch fresh data if there is no cache or if favorites were added/removed
        if (!loadedFromCache || listChanged)
        {
            await UpdateFavoritesWeatherAsync(favorites);
        }
    }

    // Reads the current location weather already saved by MainPage (no API call)
    private void LoadBaseCity()
    {
        BaseCityLabel.Text = Preferences.Get("CurrentCityName", "Current Location");

        string weatherFile = Path.Combine(FileSystem.Current.AppDataDirectory, "weather.json");
        if (!File.Exists(weatherFile))
        {
            BaseTempLabel.Text = "--";
            BaseConditionLabel.Text = "Open Main Page first";
            return;
        }

        try
        {
            string json = File.ReadAllText(weatherFile);
            WeatherData? data = JsonSerializer.Deserialize<WeatherData>(json);

            // Display current temperature and weather description if available
            if (data?.current != null)
            {
                BaseTempLabel.Text = App.FormatTemp(data.current.temperature_2m);
                BaseConditionLabel.Text = $"{MainPage.GetDescription(data.current.weather_code)} • feels like {App.FormatTemp(data.current.apparent_temperature)}";
            }
        }
        catch (Exception)
        {
            // Fallback message if weather.json is corrupted or unreadable
            BaseTempLabel.Text = "--";
            BaseConditionLabel.Text = "Unavailable";
        }
    }

    // Reads favourites.json and returns saved favorite cities (empty list on first run or error)
    private List<CityLocation> LoadFavoriteCities()
    {
        try
        {
            if (!File.Exists(_favoritesFile))
                return new List<CityLocation>();

            string json = File.ReadAllText(_favoritesFile);
            return JsonSerializer.Deserialize<List<CityLocation>>(json) ?? new List<CityLocation>();
        }
        catch (Exception)
        {
            return new List<CityLocation>();
        }
    }

    // Fetches 5-day weather for every favorite city and saves results to compare_cache.json
    private async Task UpdateFavoritesWeatherAsync(List<CityLocation> favorites)
    {
        // Disable the button while downloading to prevent duplicate requests
        BTNUpdate.IsEnabled = false;
        BTNUpdate.Text = "UPDATING...";

        try
        {
            var cards = new List<CompareCityCard>();

            foreach (CityLocation city in favorites)
            {
                // Format coordinates with a dot decimal separator for the API URL
                string lat = city.Latitude.ToString("F4", CultureInfo.InvariantCulture);
                string lon = city.Longitude.ToString("F4", CultureInfo.InvariantCulture);

                // Build the Open-Meteo request URL for current and 5-day daily weather
                string url = "https://api.open-meteo.com/v1/forecast"
                    + $"?latitude={lat}&longitude={lon}"
                    + "&current=temperature_2m,apparent_temperature,weather_code"
                    + "&daily=weather_code,temperature_2m_max,temperature_2m_min,precipitation_probability_max,wind_speed_10m_max"
                    + "&forecast_days=5&timezone=auto";

                string json = await App.Http.GetStringAsync(url);
                WeatherData? data = JsonSerializer.Deserialize<WeatherData>(json);

                // Create the summary card for this city
                var card = new CompareCityCard
                {
                    CityName = city.City.ToUpper(),
                    CurrentTemp = data?.current != null ? App.FormatTemp(data.current.temperature_2m) : "--",
                    Description = data?.current != null
                        ? $"{MainPage.GetDescription(data.current.weather_code)} • feels like {App.FormatTemp(data.current.apparent_temperature)}"
                        : ""
                };

                // Add up to 5 daily forecast rows to the card
                if (data?.daily?.time != null)
                {
                    for (int i = 0; i < Math.Min(5, data.daily.time.Count); i++)
                    {
                        DateTime date = DateTime.Parse(data.daily.time[i], CultureInfo.InvariantCulture);
                        card.ForecastRows.Add(new ForecastRow
                        {
                            DayName = date.ToString("ddd", CultureInfo.InvariantCulture),
                            TempRange = $"{App.FormatTemp(data.daily.temperature_2m_max[i], 0)} / {App.FormatTemp(data.daily.temperature_2m_min[i], 0)}",
                            RainChance = $"{data.daily.precipitation_probability_max[i]}%",
                            WindSpeed = $"{data.daily.wind_speed_10m_max[i]:F0} km/h"
                        });
                    }
                }

                cards.Add(card);
            }

            // Save the new cards and current timestamp to compare_cache.json
            var cache = new CompareCache
            {
                LastUpdated = DateTime.Now.ToString("dd/MM/yyyy HH:mm"),
                Cards = cards
            };

            string cacheJson = JsonSerializer.Serialize(cache);
            await File.WriteAllTextAsync(_cacheFile, cacheJson);

            // Show the updated timestamp and cards on screen
            LBLLastUpdated.Text = $"Last updated: {cache.LastUpdated}";
            BindableLayout.SetItemsSource(FavoritesCardsList, cache.Cards);
        }
        catch (Exception)
        {
            // Keep showing saved data if the device is offline or the API fails
            await DisplayAlertAsync("Offline", "Could not refresh forecasts. Showing saved data if available.", "OK");
            LoadCacheFromFile();
        }
        finally
        {
            // Re-enable the button whether the request succeeded or failed
            BTNUpdate.Text = "UPDATE FORECASTS";
            BTNUpdate.IsEnabled = true;
        }
    }

    // Checks if the cities saved in the cache match the current favorites list
    private bool HasFavoritesChanged(List<CityLocation> currentFavorites)
    {
        try
        {
            if (!File.Exists(_cacheFile))
                return true;

            string json = File.ReadAllText(_cacheFile);
            CompareCache? cache = JsonSerializer.Deserialize<CompareCache>(json);
            if (cache == null)
                return true;

            // Sort both city name lists so order differences don't trigger an extra refresh
            var cachedNames = cache.Cards.Select(c => c.CityName).OrderBy(n => n).ToList();
            var currentNames = currentFavorites.Select(c => c.City.ToUpper()).OrderBy(n => n).ToList();

            return !cachedNames.SequenceEqual(currentNames);
        }
        catch (Exception)
        {
            return true;
        }
    }

    // Loads previously saved cards and timestamp from compare_cache.json
    private bool LoadCacheFromFile()
    {
        try
        {
            if (!File.Exists(_cacheFile))
                return false;

            string json = File.ReadAllText(_cacheFile);
            CompareCache? cache = JsonSerializer.Deserialize<CompareCache>(json);

            if (cache == null || cache.Cards.Count == 0)
                return false;

            // Display cached timestamp and city cards
            LBLLastUpdated.Text = $"Last updated: {cache.LastUpdated}";
            BindableLayout.SetItemsSource(FavoritesCardsList, cache.Cards);
            return true;
        }
        catch (Exception)
        {
            return false;
        }
    }

    // Shows the empty state UI and hides the cards and update button
    private void ShowEmptyState()
    {
        EmptyStateLayout.IsVisible = true;
        FavoritesScrollView.IsVisible = false;
        UpdateButtonContainer.IsVisible = false;
    }

    // Shows the favorite city cards and update button
    private void ShowFavoritesState()
    {
        EmptyStateLayout.IsVisible = false;
        FavoritesScrollView.IsVisible = true;
        UpdateButtonContainer.IsVisible = true;
    }

    // Re-checks favourites.json and fetches fresh weather from Open-Meteo
    private async void BTNUpdate_Clicked(object? sender, EventArgs e)
    {
        List<CityLocation> favorites = LoadFavoriteCities();
        if (favorites.Count == 0)
        {
            ShowEmptyState();
            return;
        }

        await UpdateFavoritesWeatherAsync(favorites);
    }

    // Navigates to the Favorites page when the user clicks the empty state button
    private async void BTNGoToFavorites_Clicked(object? sender, EventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(FavoritesPage));
    }

    // Opens the Open-Meteo website in the browser when clicking the credit link
    private async void OnOpenMeteoTapped(object? sender, TappedEventArgs e)
    {
        await Launcher.Default.OpenAsync("https://open-meteo.com/");
    }
}