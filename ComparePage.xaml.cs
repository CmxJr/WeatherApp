using System.Globalization;
using System.Text.Json;

namespace WeatherAppTutorial;

// Simple model for one card in the ScrollView
public class CompareCityCard
{
    public string CityName { get; set; } = "";
    public string Description { get; set; } = "";
    public string CurrentTemp { get; set; } = "";
    public List<ForecastRow> ForecastRows { get; set; } = new();

}

// Simple model saved into compare_cache.json (stores data + timestamp)
public class CompareCache
{
    public string LastUpdated { get; set; } = "";
    public List<CompareCityCard> Cards { get; set; } = new();
}

public partial class ComparePage : ContentPage
{
    private readonly string _cacheFile = Path.Combine(FileSystem.Current.AppDataDirectory, "compare_cache.json");
    private readonly string _favoritesFile = Path.Combine(FileSystem.Current.AppDataDirectory, "favourites.json");

    public ComparePage()
    {
        InitializeComponent();
    }

    // Runs every time the page opens (including when coming back from Favorites)
    protected override async void OnAppearing()
    {
        base.OnAppearing();

        LoadBaseCity();

        List<CityLocation> favorites = LoadFavoriteCities();

        if (favorites.Count == 0)
        {
            ShowEmptyState();
            return;
        }

        ShowFavoritesState();

        // Try loading saved cache first to avoid unnecessary API calls
        bool loadedFromCache = LoadCacheFromFile();
        bool listChanged = HasFavoritesChanged(favorites);

        // If no cache exists yet, fetch from Open-Meteo right away
        if (!loadedFromCache)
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

        string json = File.ReadAllText(weatherFile);
        WeatherData? data = JsonSerializer.Deserialize<WeatherData>(json);

        if (data?.current != null)
        {
            BaseTempLabel.Text = App.FormatTemp(data.current.temperature_2m);
            BaseConditionLabel.Text = $"{MainPage.GetDescription(data.current.weather_code)} • feels like {App.FormatTemp(data.current.apparent_temperature)}";
        }
    }

    // Reads favourites.json and returns only cities marked with the star
    private List<CityLocation> LoadFavoriteCities()
    {
            if (!File.Exists(_favoritesFile))
        {
            return new List<CityLocation>();
        }

        string json = File.ReadAllText(_favoritesFile);
        return JsonSerializer.Deserialize<List<CityLocation>>(json) ?? new List<CityLocation>();
    }

    // Fetches 5-day weather for every favorite city and saves to compare_cache.json
    private async Task UpdateFavoritesWeatherAsync(List<CityLocation> favorites)
    {
        BTNUpdate.IsEnabled = false;
        BTNUpdate.Text = "UPDATING...";

        try
        {
            var cards = new List<CompareCityCard>();

            foreach (CityLocation city in favorites)
            {
                string lat = city.Latitude.ToString("F4", CultureInfo.InvariantCulture);
                string lon = city.Longitude.ToString("F4", CultureInfo.InvariantCulture);

                string url = "https://api.open-meteo.com/v1/forecast"
                    + $"?latitude={lat}&longitude={lon}"
                    + "&current=temperature_2m,apparent_temperature,weather_code"
                    + "&daily=weather_code,temperature_2m_max,temperature_2m_min,precipitation_probability_max,wind_speed_10m_max"
                    + "&forecast_days=5&timezone=auto";

                string json = await App.Http.GetStringAsync(url);
                WeatherData? data = JsonSerializer.Deserialize<WeatherData>(json);

                var card = new CompareCityCard
                {
                    CityName = city.City.ToUpper(),
                    CurrentTemp = data?.current != null ? App.FormatTemp(data.current.temperature_2m) : "--",
                    Description = data?.current != null
                    ? $"{MainPage.GetDescription(data.current.weather_code)} • feels like {App.FormatTemp(data.current.apparent_temperature)}"
                    : ""
                };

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
                            WindSpeed = $"{data.daily.wind_speed_10m_max[i]:F0} km/h"                        });
                    }
                }

                cards.Add(card);
            }

            // Save cards + current timestamp to compare_cache.json
            var cache = new CompareCache
            {
                LastUpdated = DateTime.Now.ToString("dd/MM/yyyy HH:mm"),
                Cards = cards
            };

            string cacheJson = JsonSerializer.Serialize(cache);
            await File.WriteAllTextAsync(_cacheFile, cacheJson);

            // Display on screen
            LBLLastUpdated.Text = $"Last updated: {cache.LastUpdated}";
            BindableLayout.SetItemsSource(FavoritesCardsList, cache.Cards);
        }
        catch (Exception)
        {
            await DisplayAlertAsync("Offline", "Could not refresh forecasts. Showing saved data if available.", "OK");
            LoadCacheFromFile();
        }
        finally
        {
            BTNUpdate.Text = "UPDATE FORECASTS";
            BTNUpdate.IsEnabled = true;
        }
    }

    private bool HasFavoritesChanged(List<CityLocation> currentFavorites)
{
    if (!File.Exists(_cacheFile))
        return true;

    string json = File.ReadAllText(_cacheFile);
    CompareCache? cache = JsonSerializer.Deserialize<CompareCache>(json);
    if (cache == null)
        return true;

    var cachedNames = cache.Cards.Select(c => c.CityName).OrderBy(n => n).ToList();
    var currentNames = currentFavorites.Select(c => c.City.ToUpper()).OrderBy(n => n).ToList();

    return !cachedNames.SequenceEqual(currentNames);
}

    // Loads previously saved cards and timestamp from compare_cache.json
    private bool LoadCacheFromFile()
    {
        if (!File.Exists(_cacheFile))
        {
            return false;
        }

        string json = File.ReadAllText(_cacheFile);
        CompareCache? cache = JsonSerializer.Deserialize<CompareCache>(json);

        if (cache == null || cache.Cards.Count == 0)
        {
            return false;
        }

        LBLLastUpdated.Text = $"Last updated: {cache.LastUpdated}";
        BindableLayout.SetItemsSource(FavoritesCardsList, cache.Cards);
        return true;
    }

    private void ShowEmptyState()
    {
        EmptyStateLayout.IsVisible = true;
        FavoritesScrollView.IsVisible = false;
        UpdateButtonContainer.IsVisible = false;
    }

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

    // Shortcut button shown when there are no favorites yet
    private async void BTNGoToFavorites_Clicked(object? sender, EventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(FavoritesPage));
    }

    // Opens the Open-Meteo website when clicking the attribution link
    private async void OnOpenMeteoTapped(object? sender, TappedEventArgs e)
    {
        await Launcher.Default.OpenAsync("https://open-meteo.com/");
    }
}