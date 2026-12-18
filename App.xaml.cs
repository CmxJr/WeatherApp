using Microsoft.Extensions.DependencyInjection;

namespace WeatherAppTutorial;

public partial class App : Application
{
	public static HttpClient Http { get; } = new HttpClient();

	public App()
	{
		InitializeComponent();
		Http.DefaultRequestHeaders.UserAgent.ParseAdd("WeatherApp/1.0 (student project)");

	}

	protected override Window CreateWindow(IActivationState? activationState)
	{
		return new Window(new AppShell());
	}

	// Returns the custom profile image path if saved; otherwise falls back to the selected character avatar
	public static string GetProfileImageSource()
	{
		// Read the saved custom image path from local Preferences
		string customPath = Preferences.Get("CustomProfilePath", string.Empty);

		// If a custom photo was picked and still exists on disk, return its file path
		if (!string.IsNullOrEmpty(customPath) && File.Exists(customPath))
		{
			return customPath;
		}

		// Otherwise, read the chosen character ("cat" or "robot") and return its default portrait
		string character = Preferences.Get("SelectedCharacter", "cat");
		return $"{character}_profile.jpeg";
	}

	public static string FormatTemp(double celsius, int decimals = 1)
{
    string unit = Preferences.Get("TemperatureUnit", "C");

    if (unit == "F")
    {
        double fahrenheit = (celsius * 9.0 / 5.0) + 32.0;
        return $"{fahrenheit.ToString($"F{decimals}")}°F";
    }

    return $"{celsius.ToString($"F{decimals}")}°C";
}

	
}