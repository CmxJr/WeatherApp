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

   
}