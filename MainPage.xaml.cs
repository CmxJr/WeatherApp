using System.Globalization;
using System.Text.Json;
namespace WeatherAppTutorial;

public partial class MainPage : ContentPage
{
	public MainPage()
	{
		InitializeComponent();
		_ = GetLocation();
	}





	public async Task GetLocation()
	{
		try
		{
			LBLLocation.Text = "Searching for current location...";
			await Task.Delay(1000);


			var request = new GeolocationRequest(GeolocationAccuracy.Best, TimeSpan.FromSeconds(10));
			Location? location = await Geolocation.GetLocationAsync(request);
			

			

			if (location != null)
			{
				var localNames = await Geocoding.GetPlacemarksAsync(location);
				var localName = localNames?.FirstOrDefault();

				string city = localName?.Locality ?? localName?.SubAdminArea ?? "";
				string region = localName?.AdminArea ?? "";
				string country = localName?.CountryName ?? "";

				LBLLocation.Text =$"\n{city}, {region}, {country}";

				CityLabel.Text = $"{city}";
			
				
				//calling getweather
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

        string url = "https://api.open-meteo.com/v1/forecast"
            + $"?latitude={lat}&longitude={lon}"
            + "&current=temperature_2m,relative_humidity_2m,apparent_temperature,precipitation,weather_code,wind_speed_10m"
            + "&daily=weather_code,temperature_2m_max,temperature_2m_min,precipitation_probability_max,wind_speed_10m_max"
            + "&forecast_days=7&timezone=auto";

        string fileName = Path.Combine(FileSystem.Current.AppDataDirectory, "weather.json");
		string json;
		try
		{
			json = await App.Http.GetStringAsync(url);
			File.WriteAllText(fileName, json);   // store the new verstion
		}
		catch (HttpRequestException)
		{
			if (File.Exists(fileName))
			{
				json = File.ReadAllText(fileName);   // no connection, uses the last version available
				LBLForecast.Text = "(offline: showing saved data)";
			}
			else
			{
				LBLCurrent.Text = "No connection and no saved data.";
				return;
			}
		}
        WeatherData data = JsonSerializer.Deserialize<WeatherData>(json);

		// Updating labels Ceulsius
		LBLTemp.Text = $"{data.current.temperature_2m:F1}°C";

		// Updating label, using the GetDescription method to convert the weather code into description

        LBLCurrent.Text = GetDescription(data.current.weather_code)
   		 + $"\n{data.current.temperature_2m:F1} °C "
    	+ $"(feels like {data.current.apparent_temperature:F1} °C)";

        string forecast = "";

        for (int i = 0; i < data.daily.time.Count; i++)
        {
            forecast += $"{data.daily.time[i]}:  "
    		+ GetDescription(data.daily.weather_code[i]) + "  "
   	 		+ $"{data.daily.temperature_2m_min[i]:F0}° / {data.daily.temperature_2m_max[i]:F0}°C"
                + $"  wind {data.daily.wind_speed_10m_max[i]:F0} km/h\n";
        }
        LBLForecast.Text += forecast;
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
private string GetDescription(int code)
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



	private async void BTNUpdateLocation_Clicked(object? sender, EventArgs e)
	{
		await GetLocation();
	}

	private async void BTNActivitPlanner_Clicked(object? sender, EventArgs e)
	{
		// Implementation for activity planner button
	}

	private async void BTNCompare_Clicked(object? sender, EventArgs e)
	{
		// Implementation for compare weather button
	}

}
