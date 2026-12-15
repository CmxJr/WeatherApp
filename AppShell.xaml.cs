namespace WeatherAppTutorial;

public partial class AppShell : Shell
{
	public AppShell()
	{
		InitializeComponent();
		Routing.RegisterRoute(nameof(ActivityPlannerPage), typeof(ActivityPlannerPage));
	}
}
