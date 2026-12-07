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

			//Location location = await Geolocation.GetLastKnownLocationAsync();

			var request = new GeolocationRequest(GeolocationAccuracy.Medium, TimeSpan.FromSeconds(10));
			Location location = await Geolocation.GetLocationAsync(request);
			

			var localNames = await Geocoding.GetPlacemarksAsync(location);
			var localName = localNames?.FirstOrDefault();

			if (location != null)
			{
				LBLLocation.Text = $"Latitude: {location.Latitude:F4}, \nLongitude: {location.Longitude:F4}" + 
					$"\n{localName.SubAdminArea}, {localName.AdminArea}, {localName.CountryCode}";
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

	private async void BTNUpdateLocation_Clicked(object? sender, EventArgs e)
	{
		await GetLocation();
	}

}
