namespace WeatherAppTutorial;
public partial class FavoritesPage : ContentPage
{
    public FavoritesPage()
    {
        InitializeComponent();
    }

    private async void BTNaddNewCity_Clicked(object? sender, EventArgs e)
	{
		await DisplayAlertAsync("Add New City", "Add new city screen coming soon.", "OK");
	}

    private async void BTNToggleFavourite_Clicked(object? sender, EventArgs e)
	{
		await DisplayAlertAsync("Toggle Favourite", "Favourite toggled.", "OK");
	}


   
}