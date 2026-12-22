using System.Globalization;
using System.Text.Json;

namespace WeatherAppTutorial;

public partial class MainPage : ContentPage
{
	public MainPage()
	{
		InitializeComponent();
	}

	// Refreshes profile image, character artwork, and weather data whenever the page appears
	protected override async void OnAppearing()
	{
		base.OnAppearing();

		string character = Preferences.Get("SelectedCharacter", "cat");
		ProfileIconImage.Source = App.GetProfileImageSource();
		IMGCharacter.Source = $"{character}_profile.jpeg";

		await GetLocation();
	}

	// Requests GPS permission, retrieves device coordinates, and reverse-geocodes them into a city name
	public async Task GetLocation()
	{
		try
		{
			LBLLocation.Text = "Searching for current location...";

			var status = await Permissions.CheckStatusAsync<Permissions.LocationWhenInUse>();
			if (status != PermissionStatus.Granted)
			{
				status = await Permissions.RequestAsync<Permissions.LocationWhenInUse>();
			}

			if (status != PermissionStatus.Granted)
			{
				LBLLocation.Text = "Location permission denied.";
				return;
			}

			// Try cached location first for faster startup, then fall back to a fresh GPS request
			Location? location = await Geolocation.GetLastKnownLocationAsync();
			if (location == null)
			{
				var request = new GeolocationRequest(GeolocationAccuracy.Medium, TimeSpan.FromSeconds(15));
				location = await Geolocation.GetLocationAsync(request);
			}

            if (location != null)
            {
				#if WINDOWS
					// Windows requires a MapServiceToken for reverse geocoding, so hide the city labels and collapse the space
					CityLabel.IsVisible = false;
					LBLLocation.IsVisible = false;
					Preferences.Set("CurrentCityName", "Current Location");
				#else
                CityLabel.IsVisible = true;
                LBLLocation.IsVisible = true;

                string city = "Current Location";
                string region = "";
                string country = "";

                // Convert latitude and longitude into readable city, region, and country names
                var localNames = await Geocoding.GetPlacemarksAsync(location);
                var localName = localNames?.FirstOrDefault();

                if (localName != null)
                {
                    city = localName.Locality ?? localName.SubAdminArea ?? city;
                    region = localName.AdminArea ?? "";
                    country = localName.CountryName ?? "";
                }

                var parts = new[] { city, region, country }.Where(p => !string.IsNullOrWhiteSpace(p));
                LBLLocation.Text = $"\n{string.Join(", ", parts)}";
                CityLabel.Text = city;

                // Persist the current city name so ComparePage can reference it
                Preferences.Set("CurrentCityName", city);
#endif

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

	// Fetches weather JSON from the Open-Meteo API, caches it locally for offline use, and updates the UI
	public async Task GetWeather(double latitude, double longitude)
	{
		try
		{
			LBLForecast.Text = "";

			// Force dot as decimal separator regardless of device locale so the query URL remains valid
			string lat = latitude.ToString("F4", CultureInfo.InvariantCulture);
			string lon = longitude.ToString("F4", CultureInfo.InvariantCulture);

			string url = "https://api.open-meteo.com/v1/forecast"
				+ $"?latitude={lat}&longitude={lon}"
				+ "&current=temperature_2m,relative_humidity_2m,apparent_temperature,precipitation,weather_code,wind_speed_10m"
				+ "&daily=weather_code,temperature_2m_max,temperature_2m_min,precipitation_probability_max,wind_speed_10m_max"
				+ "&forecast_days=7&timezone=auto";

			string fileName = Path.Combine(FileSystem.Current.AppDataDirectory, "weather.json");
			string json;

			try
			{
				// Download latest forecast JSON and overwrite the local offline cache
				json = await App.Http.GetStringAsync(url);
				File.WriteAllText(fileName, json);

				string updatedAt = DateTime.Now.ToString("dd/MM/yyyy HH:mm");
				Preferences.Set("WeatherLastUpdated", updatedAt);
				LBLLastUpdated.Text = $"Last updated: {updatedAt}";
			}
			catch (HttpRequestException)
			{
				// When offline, fall back to the last cached JSON file if available
				if (File.Exists(fileName))
				{
					json = File.ReadAllText(fileName);
					LBLForecast.Text = "(offline: showing saved data)";

					string updatedAt = Preferences.Get("WeatherLastUpdated", "--");
					LBLLastUpdated.Text = $"Last updated: {updatedAt} (offline)";
				}
				else
				{
					LBLCurrent.Text = "No connection and no saved data.";
					return;
				}
			}

			// Deserialize the raw Open-Meteo JSON response into strongly typed WeatherData objects
			WeatherData? data = JsonSerializer.Deserialize<WeatherData>(json);

			if (data?.current != null)
			{
				LBLTemp.Text = App.FormatTemp(data.current.temperature_2m);
				LBLCurrent.Text = GetDescription(data.current.weather_code)
					+ $"\nfeels like {App.FormatTemp(data.current.apparent_temperature)}";
				IMGCharacter.Source = GetCharacterImage(data.current.weather_code);
			}

			if (data?.daily?.time != null)
			{
				var rows = new List<ForecastRow>();
				int daysCount = Math.Min(5, data.daily.time.Count);

				for (int i = 0; i < daysCount; i++)
				{
					// Parse ISO date string (e.g. "2026-12-09") into a short weekday name ("Wed", "Thu", etc.)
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

				BindableLayout.SetItemsSource(ForecastList, rows);
			}
		}
		catch (Exception ex)
		{
			await DisplayAlertAsync("Error loading weather", ex.Message, "OK");
		}
	}

	// Maps Open-Meteo WMO weather codes to short readable descriptions
	public static string GetDescription(int code) => code switch
	{
		0 => "Clear sky",
		1 or 2 => "Partly cloudy",
		3 => "Overcast",
		45 or 48 => "Fog",
		51 or 53 or 55 => "Drizzle",
		61 or 63 or 65 => "Rain",
		71 or 73 or 75 => "Snow",
		80 or 81 or 82 => "Rain showers",
		95 or 96 or 99 => "Thunderstorm",
		_ => "Unknown"
	};

	// Combines the saved character preference ("cat" or "robot") with the weather code to build the image filename
	public static string GetCharacterImage(int code)
	{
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

	// Navigation and action handlers
	private async void BTNUpdateLocation_Clicked(object? sender, EventArgs e)
	{
		await GetLocation();
	}

	private async void BTNActivityPlanner_Clicked(object? sender, EventArgs e)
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
	// Opens the Open-Meteo website in the default browser for CC-BY 4.0 attribution
	private async void OnOpenMeteoTapped(object? sender, TappedEventArgs e)
	{
		await Launcher.Default.OpenAsync("https://open-meteo.com/");
	}
}