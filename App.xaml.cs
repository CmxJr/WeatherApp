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
}