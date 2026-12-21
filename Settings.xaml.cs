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

        // Highlight previously selected theme (defaults to Auto)
        string theme = Preferences.Get("AppTheme", "Auto");
        HighlightTheme(theme);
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
        SetSelected(BTNCelsius, isCelsius);
        SetSelected(BTNFahrenheit, !isCelsius);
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

        SetCardSelected(CatCard, CatLabel, isCat, "CAT");
        SetCardSelected(RobotCard, RobotLabel, !isCat, "ROBOT");
    }

    private void BTNThemeAuto_Clicked(object? sender, EventArgs e)
    {
        App.ApplyTheme("Auto");
        HighlightTheme("Auto");
    }

    private void BTNThemeLight_Clicked(object? sender, EventArgs e)
    {
        App.ApplyTheme("Light");
        HighlightTheme("Light");
    }

    private void BTNThemeDark_Clicked(object? sender, EventArgs e)
    {
        App.ApplyTheme("Dark");
        HighlightTheme("Dark");    
    }

    private void HighlightTheme(string theme)
    {
        SetSelected(BTNThemeAuto, theme == "Auto");
        SetSelected(BTNThemeLight, theme == "Light");
        SetSelected(BTNThemeDark, theme == "Dark");
    }

    private static void SetSelected(Button btn, bool isSelected)
    {
        string key = isSelected ? "SelectedButtonStyle" : "UnselectedButtonStyle";
        btn.Style = (Style)Application.Current!.Resources[key];
    }

    private static void SetCardSelected(Border card, Label label, bool isSelected, string name)
{
    string cardKey = isSelected ? "SelectedCardStyle" : "UnselectedCardStyle";
    string labelKey = isSelected ? "SelectedCardLabelStyle" : "UnselectedCardLabelStyle";

    card.Style = (Style)Application.Current!.Resources[cardKey];
    label.Style = (Style)Application.Current!.Resources[labelKey];
    label.Text = isSelected ? $"{name} ★" : name;
}

    

   
}