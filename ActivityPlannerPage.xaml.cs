namespace WeatherAppTutorial;
public partial class ActivityPlannerPage : ContentPage
{
    public ActivityPlannerPage()
    {
        InitializeComponent();
    }

    private async void BTNNewActivity_Clicked(object? sender, EventArgs e)
	{
		await DisplayAlertAsync("New Activity", "New activity screen coming soon.", "OK");
	}

    private async void BTNProfile_Clicked(object? sender, EventArgs e)
	{
		await DisplayAlertAsync("Profile", "Profile screen coming soon.", "OK");
	}

    private async void BTNConfig_Clicked(object? sender, EventArgs e)
	{
		await DisplayAlertAsync("Config", "Settings screen coming soon.", "OK");
	}

   
}