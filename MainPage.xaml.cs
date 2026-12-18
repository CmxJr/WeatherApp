using System.Globalization;
using System.Text.Json;
namespace WeatherAppTutorial;

public partial class MainPage : ContentPage
{
	public MainPage()
	{
		InitializeComponent();
	}

	// Runs automatically every time the page appears on the screen
	protected override async void OnAppearing()
	{
		base.OnAppearing();
		//get saved character from preferences and set the image source accordingly
		string character = Preferences.Get("SelectedCharacter", "cat");
		//get saved weather unit
		//get saved profile picture pathway
		ProfileIconImage.Source = App.GetProfileImageSource();
    	IMGCharacter.Source = $"{character}_profile.jpeg";
		await GetLocation();
	}




// Gets the device's GPS coordinates and converts them into a city name
	public async Task GetLocation()
	{
		try
		{
			LBLLocation.Text = "Searching for current location...";
			//await Task.Delay(1000);
			var status = await Permissions.CheckStatusAsync<Permissions.LocationWhenInUse>();
			if (status != PermissionStatus.Granted)
			{ // Ask the user for location permission if not granted yet
				status = await Permissions.RequestAsync<Permissions.LocationWhenInUse>();
			}
			if (status != PermissionStatus.Granted)
			{// Stop here if the user denied the permission
				LBLLocation.Text = "Location permission denied.";
				return;
			}
			// First, try to get the last known location from cache (fast on Mac/mobile)
			Location? location = await Geolocation.GetLastKnownLocationAsync();

				if (location == null)
				{// If there is no cached location, request a fresh one (15-second timeout)
				var request = new GeolocationRequest(GeolocationAccuracy.Medium, TimeSpan.FromSeconds(15));
				location = await Geolocation.GetLocationAsync(request);
				}

			if (location != null)
			{	// Convert latitude and longitude into human-readable place names
				var localNames = await Geocoding.GetPlacemarksAsync(location);
				var localName = localNames?.FirstOrDefault();
				// Safely get city, region, and country (use empty string if null)
				string city = localName?.Locality ?? localName?.SubAdminArea ?? "";
				string region = localName?.AdminArea ?? "";
				string country = localName?.CountryName ?? "";
				// Update the location labels on the screen
				LBLLocation.Text =$"\n{city}, {region}, {country}";
				CityLabel.Text = $"{city}";
				// Save the current city name in local storage for compare page use
				Preferences.Set("CurrentCityName", city);
			
				
				//calling getweather(latitude,longitude)
				await GetWeather(location.Latitude, location.Longitude);
			}
			else
			{
				LBLLocation.Text = "Unable to determine location.";
			}
		}
		catch (FeatureNotSupportedException fnsEx)
		{
			await DisplayAlertAsync("Error: GPS not supported", fnsEx.Message, "OK");
		}
		catch (PermissionException pEx)
		{
			await DisplayAlertAsync("Error: Permission denied", pEx.Message, "OK");
		}
		catch (Exception ex)
		{
			await DisplayAlertAsync("Error: An unexpected error occurred", ex.Message, "OK");
		}
		
	}

	public async Task GetWeather(double latitude, double longitude)
{
    try
    {
        LBLForecast.Text = "";

        // InvariantCulture: força o ponto decimal. Num computador em português, "53,27" quebraria a URL.
        string lat = latitude.ToString("F4", CultureInfo.InvariantCulture);
        string lon = longitude.ToString("F4", CultureInfo.InvariantCulture);
		// Build the API request URL with current and 7-day daily parameters
        string url = "https://api.open-meteo.com/v1/forecast"
            + $"?latitude={lat}&longitude={lon}"
            + "&current=temperature_2m,relative_humidity_2m,apparent_temperature,precipitation,weather_code,wind_speed_10m"
            + "&daily=weather_code,temperature_2m_max,temperature_2m_min,precipitation_probability_max,wind_speed_10m_max"
            + "&forecast_days=7&timezone=auto";
		// Local file path to save the weather JSON for offline use
        string fileName = Path.Combine(FileSystem.Current.AppDataDirectory, "weather.json");
		string json;
		try
		{	// Download fresh weather data from the internet and save it locally
			json = await App.Http.GetStringAsync(url);
			File.WriteAllText(fileName, json);   // store the new verstion

			// Save the exact time the weather data was retrieved
			string updatedAt = DateTime.Now.ToString("dd/MM/yyyy HH:mm");
			Preferences.Set("WeatherLastUpdated", updatedAt);
			LBLLastUpdated.Text = $"Last updated: {updatedAt}";
		}
		catch (HttpRequestException)
		{
			if (File.Exists(fileName))// If offline, try loading the last saved weather file
			{
				json = File.ReadAllText(fileName);   // no connection, uses the last version available
				LBLForecast.Text = "(offline: showing saved data)";
				// Show the saved timestamp when displaying cached offline data
				string updatedAt = Preferences.Get("WeatherLastUpdated", "--");
				LBLLastUpdated.Text = $"Last updated: {updatedAt} (offline)";
			}
			else
			{
				LBLCurrent.Text = "No connection and no saved data.";
				return;
			}
		}
		// Convert the JSON text into C# WeatherData objects
        WeatherData? data = JsonSerializer.Deserialize<WeatherData>(json);

		if (data?.current != null)
			{
				// Display the main temperature passing throuh the FormatTempFunction
				LBLTemp.Text = App.FormatTemp(data.current.temperature_2m);

				// Display weather condition text and "feels like" temperature
				LBLCurrent.Text = GetDescription(data.current.weather_code)
					+ $"\nfeels like {App.FormatTemp(data.current.apparent_temperature)}";

				// Updates the character image based on current weather code
    			IMGCharacter.Source = GetCharacterImage(data.current.weather_code);
			}
		if (data?.daily?.time != null)
			{
				var rows = new List<ForecastRow>();
        		int daysCount = Math.Min(5, data.daily.time.Count);

        for (int i = 0; i < daysCount; i++)
        {
            // Converts "2026-12-09" into short day name ("Wed", "Thu", etc.)
            DateTime date = DateTime.Parse(data.daily.time[i], CultureInfo.InvariantCulture);
            string dayName = date.ToString("ddd", CultureInfo.InvariantCulture);

            rows.Add(new ForecastRow
            {
                DayName = dayName,
				TempRange = $"{App.FormatTemp(data.daily.temperature_2m_max[i], 0)} / {App.FormatTemp(data.daily.temperature_2m_min[i], 0)}",
				RainChance = $"{data.daily.precipitation_probability_max[i]}%",
                WindSpeed = $"{data.daily.wind_speed_10m_max[i]:F0} km/h"
            });
        }

        // Sends the 5 rows to the XAML table
        BindableLayout.SetItemsSource(ForecastList, rows);
			}
    }
    catch (HttpRequestException)
    {
        LBLCurrent.Text = "No connection or the server did not answer.";
    }
    catch (Exception ex)
    {
        await DisplayAlertAsync("Error loading weather", ex.Message, "OK");
    }
}
public static string GetDescription(int code)
{
    switch (code)
    {
        case 0: return "Clear sky";
        case 1:
        case 2: return "Partly cloudy";
        case 3: return "Overcast";
        case 45:
        case 48: return "Fog";
        case 51:
        case 53:
        case 55: return "Drizzle";
        case 61:
        case 63:
        case 65: return "Rain";
        case 71:
        case 73:
        case 75: return "Snow";
        case 80:
        case 81:
        case 82: return "Rain showers";
        case 95:
        case 96:
        case 99: return "Thunderstorm";
        default: return "Unknown";
    }
}

// Combines the saved character ("cat" or "robot") with the weather code to pick the right image
public static string GetCharacterImage(int code)
{
    // Reads the chosen character from local storage (defaults to "cat")
    string character = Preferences.Get("SelectedCharacter", "cat");

    string weatherSuffix = code switch
    {
        0 => "clear_sky",
        1 or 2 => "partly_cloudy",
        3 => "overcast",
        45 or 48 => "fog",
        51 or 53 or 55 => "drizzle",
        61 or 63 or 65 => "rain",
        71 or 73 or 75 => "snow",
        80 or 81 or 82 => "rain_showers",
        95 or 96 or 99 => "storm",
        _ => "unknown"
    };

    return $"{character}_{weatherSuffix}.jpeg";
}





	private async void BTNUpdateLocation_Clicked(object? sender, EventArgs e)
	{
		await GetLocation();
	}

	private async void BTNActivitPlanner_Clicked(object? sender, EventArgs e)
	{
		await Shell.Current.GoToAsync(nameof(ActivityPlannerPage));
	}

	private async void BTNCompare_Clicked(object? sender, EventArgs e)
	{
		await Shell.Current.GoToAsync(nameof(ComparePage));
	}

	private async void OnProfileTapped(object? sender, EventArgs e)
	{
		await Shell.Current.GoToAsync(nameof(ProfilePage));
	}

	private async void BTNLocations_Clicked(object? sender, EventArgs e)
	{
		await Shell.Current.GoToAsync(nameof(FavoritesPage));
	}

	private async void BTNConfig_Clicked(object? sender, EventArgs e)
	{
		await Shell.Current.GoToAsync(nameof(SettingsPage));
	}

}
