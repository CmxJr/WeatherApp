namespace WeatherAppTutorial;

public partial class AppShell : Shell
{
	public AppShell()
	{
		InitializeComponent();
		//Routes
		Routing.RegisterRoute(nameof(ActivityPlannerPage), typeof(ActivityPlannerPage));
		Routing.RegisterRoute(nameof(ComparePage), typeof(ComparePage));
		Routing.RegisterRoute(nameof(FavoritesPage), typeof(FavoritesPage));
		Routing.RegisterRoute(nameof(SettingsPage), typeof(SettingsPage));
		Routing.RegisterRoute(nameof(ProfilePage), typeof(ProfilePage));
		Routing.RegisterRoute(nameof(ActivityEditPage), typeof(ActivityEditPage));

	}
}
