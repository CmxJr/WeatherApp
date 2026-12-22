using System.Collections.ObjectModel;
using System.Text.Json;

namespace WeatherAppTutorial;

public partial class FavoritesPage : ContentPage
{
    // Holds the predefined cities and notifies the CollectionView when items change
    private ObservableCollection<CityLocation> _allCities = new();

    public FavoritesPage()
    {
        InitializeComponent();
        LoadPredefinedCities();
        CitiesCollection.ItemsSource = _allCities;
    }

    // Restores saved favorite cities from local JSON storage whenever the page appears
    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await LoadFavouritesAsync();
    }

    private void LoadPredefinedCities()
    {
        _allCities = new ObservableCollection<CityLocation>
        {
            new CityLocation("Galway", "Ireland", 53.2707, -9.0568),
            new CityLocation("Dublin", "Ireland", 53.3498, -6.2603),
            new CityLocation("Cork", "Ireland", 51.8985, -8.4756),
            new CityLocation("Limerick", "Ireland", 52.6638, -8.6267),
            new CityLocation("London", "United Kingdom", 51.5074, -0.1278),
            new CityLocation("Paris", "France", 48.8566, 2.3522),
            new CityLocation("Madrid", "Spain", 40.4168, -3.7038),
            new CityLocation("New York", "USA", 40.7128, -74.0060),
            new CityLocation("São Paulo", "Brazil", -23.5505, -46.6333),
            new CityLocation("Tokyo", "Japan", 35.6762, 139.6503)
        };
    }

    // Builds the file path inside the app's private local data directory
    private static string GetFavouritesPath() =>
        Path.Combine(FileSystem.Current.AppDataDirectory, "favourites.json");

    // Reads and deserializes the saved JSON file to restore favorite flags on the city list
    private async Task LoadFavouritesAsync()
    {
        try
        {
            string path = GetFavouritesPath();
            // First-run safety
            if (!File.Exists(path))
                return;

            // Read the JSON text from disk and convert it back into a List<CityLocation>
            string json = await File.ReadAllTextAsync(path);
            var savedFavorites = JsonSerializer.Deserialize<List<CityLocation>>(json) ?? new List<CityLocation>();

            // Match each city against the saved list (case-insensitive) to update its star state
            foreach (var city in _allCities)
            {
                city.IsFavorite = savedFavorites.Any(f =>
                    string.Equals(f.City, city.City, StringComparison.OrdinalIgnoreCase));
            }
        }
        catch (Exception ex)
        {
            // Safeguards against corrupted JSON or file read errors
            await DisplayAlertAsync("Load Error", $"Could not load favorites: {ex.Message}", "OK");
        }
    }

    // Filters favorite cities, serializes them as indented JSON, and writes them to disk
    private async Task SaveFavouritesAsync()
    {
        try
        {
            // Filter only the cities currently marked with a full star (IsFavorite == true)
            var favoritesToSave = _allCities
                .Where(c => c.IsFavorite)
                .ToList();

            // Format the JSON with indentation so it is easy to inspect during debugging
            var options = new JsonSerializerOptions { WriteIndented = true };
            string json = JsonSerializer.Serialize(favoritesToSave, options);

            // Persist the JSON string to AppDataDirectory/favourites.json
            string path = GetFavouritesPath();
            await File.WriteAllTextAsync(path, json);
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("Save Error", $"Could not save favorites: {ex.Message}", "OK");
        }
    }

    // Toggles the clicked city's favorite status and immediately persists the updated list
    private async void BTNToggleFavourite_Clicked(object? sender, EventArgs e)
    {
        if (sender is Button btn && btn.BindingContext is CityLocation selectedCity)
        {
            // Flip IsFavorite (true <-> false)
            selectedCity.IsFavorite = !selectedCity.IsFavorite;

            // Immediately persist the updated list to disk
            await SaveFavouritesAsync();
        }
    }
}