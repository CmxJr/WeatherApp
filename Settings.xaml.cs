namespace WeatherAppTutorial;
public partial class SettingsPage : ContentPage
{
    public SettingsPage()
    {
        InitializeComponent();
    }

    protected override async void OnAppearing()
	{
        
		base.OnAppearing();
        //Highlight previus selected character
        string character = Preferences.Get("SelectedCharacter", "");
        if(character == "cat")
        {
            HighlightCharacter("cat");
        }
        else if(character == "robot")
        {
            HighlightCharacter("robot");
        }

        // Highlight previous selected temperature unit
        string unit = Preferences.Get("TemperatureUnit", "C");
        HighlightUnit(isCelsius: unit == "C");
	}

    private async void BTNCelsius_Clicked(object? sender, EventArgs e)
	{
		HighlightUnit(isCelsius: true);
        Preferences.Set("TemperatureUnit", "C");
	}

    private async void BTNFahrenheit_Clicked(object? sender, EventArgs e)
	{
		HighlightUnit(isCelsius: false);
        Preferences.Set("TemperatureUnit", "F");
	}

    // Toggles button background colors between active yellow (#FFEFC144) and inactive white
    private void HighlightUnit(bool isCelsius)
    {
        BTNCelsius.BackgroundColor = isCelsius ? Color.FromArgb("#FFEFC144") : Colors.White;
        BTNFahrenheit.BackgroundColor = !isCelsius ? Color.FromArgb("#FFEFC144") : Colors.White;
    }

    // Visually highlights the Cat card and resets the Robot card
    private void OnCatSelected(object? sender, TappedEventArgs e)
    {
        HighlightCharacter("cat");
        Preferences.Set("SelectedCharacter", "cat");
    }

    // Visually highlights the Robot card and resets the Cat card
    private void OnRobotSelected(object? sender, TappedEventArgs e)
    {
        HighlightCharacter("robot");
        Preferences.Set("SelectedCharacter", "robot");
    }

    // Updates card background, border thickness, and label text to show active selection
    private void HighlightCharacter(string character)
    {
        bool isCat = character == "cat";

        CatCard.BackgroundColor = isCat ? Color.FromArgb("#FFEFC144") : Colors.White;
        CatCard.StrokeThickness = isCat ? 4 : 3;
        CatLabel.Text = isCat ? "CAT ★" : "CAT";

        RobotCard.BackgroundColor = !isCat ? Color.FromArgb("#FFEFC144") : Colors.White;
        RobotCard.StrokeThickness = !isCat ? 4 : 3;
        RobotLabel.Text = !isCat ? "ROBOT ★" : "ROBOT";
    }

   
}