namespace WeatherAppTutorial;
public partial class ComparePage : ContentPage
{
    public ComparePage()
    {
        InitializeComponent();
    }

    private async void BTNCompare_Clicked(object? sender, EventArgs e)
	{
		await DisplayAlertAsync("Compare Cities", "Compare cities screen coming soon.", "OK");
	}

   
}