namespace WeatherAppTutorial;

public partial class SettingsPage : ContentPage
{
    public SettingsPage()
    {
        InitializeComponent();
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();

        // Highlight previously selected character
        string character = Preferences.Get("SelectedCharacter", "");
        if (character == "cat" || character == "robot")
        {
            HighlightCharacter(character);
        }

        // Highlight previously selected temperature unit (defaults to Celsius)
        string unit = Preferences.Get("TemperatureUnit", "C");
        HighlightUnit(isCelsius: unit == "C");

        // Highlight previously selected theme (defaults to Auto)
        string theme = Preferences.Get("AppTheme", "Auto");
        HighlightTheme(theme);
    }

    private void BTNCelsius_Clicked(object? sender, EventArgs e)
    {
        HighlightUnit(isCelsius: true);
        Preferences.Set("TemperatureUnit", "C");
    }

    private void BTNFahrenheit_Clicked(object? sender, EventArgs e)
    {
        HighlightUnit(isCelsius: false);
        Preferences.Set("TemperatureUnit", "F");
    }

    // Applies selected/unselected styles to the temperature unit buttons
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

    // Applies selected/unselected styles and star indicator to the character cards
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

    // Switches a button between the global active and inactive styles
    private static void SetSelected(Button btn, bool isSelected)
    {
        string key = isSelected ? "SelectedButtonStyle" : "UnselectedButtonStyle";
        btn.Style = (Style)Application.Current!.Resources[key];
    }

    // Switches a character card and its label between active and inactive styles
    private static void SetCardSelected(Border card, Label label, bool isSelected, string name)
    {
        string cardKey = isSelected ? "SelectedCardStyle" : "UnselectedCardStyle";
        string labelKey = isSelected ? "SelectedCardLabelStyle" : "UnselectedCardLabelStyle";

        card.Style = (Style)Application.Current!.Resources[cardKey];
        label.Style = (Style)Application.Current!.Resources[labelKey];
        label.Text = isSelected ? $"{name} ★" : name;
    }
}