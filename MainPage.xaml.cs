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

				LBLLocation.Text = $"Latitude: {location.Latitude:F4}, \nLongitude: {location.Longitude:F4}" + 
					$"\n{city}, {region}, {country}";
				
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
			await DisplayAlert("Error: GPS not supported", fnsEx.Message, "OK");
		}
		catch (PermissionException pEx)
		{
			await DisplayAlert("Error: Permission denied", pEx.Message, "OK");
		}
		catch (Exception ex)
		{
			await DisplayAlert("Error: An unexpected error occurred", ex.Message, "OK");
		}
		
	}

	public async Task GetWeather(double latitude, double longitude)
{
    try
    {
        LBLCurrent.Text = "Loading weather...";

        // InvariantCulture: força o ponto decimal. Num computador em português, "53,27" quebraria a URL.
        string lat = latitude.ToString("F4", CultureInfo.InvariantCulture);
        string lon = longitude.ToString("F4", CultureInfo.InvariantCulture);

        string url = "https://api.open-meteo.com/v1/forecast"
            + $"?latitude={lat}&longitude={lon}"
            + "&current=temperature_2m,relative_humidity_2m,apparent_temperature,precipitation,weather_code,wind_speed_10m"
            + "&daily=weather_code,temperature_2m_max,temperature_2m_min,precipitation_probability_max,wind_speed_10m_max"
            + "&forecast_days=7&timezone=auto";

        string json = await App.Http.GetStringAsync(url);
        WeatherData data = JsonSerializer.Deserialize<WeatherData>(json);

        LBLCurrent.Text = $"{data.current.temperature_2m:F1} °C "
            + $"(feels like {data.current.apparent_temperature:F1} °C)"
            + $"\nHumidity: {data.current.relative_humidity_2m}%"
            + $"\nRain: {data.current.precipitation} mm"
            + $"\nWind: {data.current.wind_speed_10m:F0} km/h";

        string forecast = "";
        for (int i = 0; i < data.daily.time.Count; i++)
        {
            forecast += $"{data.daily.time[i]}:  "
                + $"{data.daily.temperature_2m_min[i]:F0}° / {data.daily.temperature_2m_max[i]:F0}°C"
                + $"  rain {data.daily.precipitation_probability_max[i]}%"
                + $"  wind {data.daily.wind_speed_10m_max[i]:F0} km/h\n";
        }
        LBLForecast.Text = forecast;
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



	private async void BTNUpdateLocation_Clicked(object? sender, EventArgs e)
	{
		await GetLocation();
	}

}
