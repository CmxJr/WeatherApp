using System.Text.Json;

namespace WeatherAppTutorial;

[QueryProperty(nameof(EditingActivity), "Activity")]
public partial class ActivityEditPage : ContentPage
{
    // Receives the selected activity when editing; remains null when creating a new one
    public PlannedActivity? EditingActivity { get; set; }

    // Holds the user's favourite cities loaded from favourites.json
    private List<CityLocation> _favouriteCities = new();

    // File path for saved activities inside the app's private data directory
    private static string ActivitiesFilePath =>
        Path.Combine(FileSystem.Current.AppDataDirectory, "activities.json");

    // File path for saved favourites (matches FavoritesPage.GetFavouritesPath)
    private static string FavouritesFilePath =>
        Path.Combine(FileSystem.Current.AppDataDirectory, "favourites.json");




    public ActivityEditPage()
    {
        InitializeComponent();
        ActivityDatePicker.Date = DateTime.Today;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        // Load saved favourite cities from disk and populate the LocationPicker
        _favouriteCities = await LoadFavouriteCitiesAsync();
        LocationPicker.ItemsSource = _favouriteCities
            .Select(c => $"{c.City}, {c.Country}")
            .ToList();

        // Update the picker placeholder based on whether any favourites exist
        if (_favouriteCities.Count == 0)
        {
            LocationPicker.Title = "No favourites saved yet";
        }
        else
        {
            LocationPicker.Title = "Select a favourite city";
        }

        // Configure the form for creating a new activity or editing an existing one
        if (EditingActivity == null)
        {
            PageTitleLabel.Text = "New Activity";
        }
        else
        {
            PageTitleLabel.Text = "Edit Activity";
            TitleEntry.Text = EditingActivity.Title;
            ActivityDatePicker.Date = EditingActivity.Date;
            NotesEditor.Text = EditingActivity.Notes;

            // Pre-select the city previously saved for this activity
            int index = _favouriteCities.FindIndex(c =>
                string.Equals(c.City, EditingActivity.LocationName, StringComparison.OrdinalIgnoreCase));

            if (index >= 0)
            {
                LocationPicker.SelectedIndex = index;
            }
        }
    }

    // Validates user input and saves the new or updated activity to activities.json
    private async void Save_Clicked(object? sender, EventArgs e)
    {
        string title = (TitleEntry.Text ?? string.Empty).Trim();
        string notes = (NotesEditor.Text ?? string.Empty).Trim();
        DateTime selectedDate = ActivityDatePicker.Date ?? DateTime.Today;

        // Input validation: ensure the activity has a title
        if (string.IsNullOrWhiteSpace(title))
        {
            await DisplayAlertAsync("Missing Title", "Please enter a title for the activity.", "OK");
            return;
        }

        // Input validation: ensure the user selected a favourite city from the Picker
        if (LocationPicker.SelectedIndex < 0 || LocationPicker.SelectedIndex >= _favouriteCities.Count)
        {
            await DisplayAlertAsync("Missing Location", "Please select a favourite city first.", "OK");
            return;
        }

        CityLocation selectedCity = _favouriteCities[LocationPicker.SelectedIndex];

        try
        {
            List<PlannedActivity> activities = await LoadActivitiesAsync();

            if (EditingActivity == null)
            {
                // Create a new activity with the selected city's coordinates
                PlannedActivity newActivity = new PlannedActivity
                {
                    Title = title,
                    LocationName = selectedCity.City,
                    Latitude = selectedCity.Latitude,
                    Longitude = selectedCity.Longitude,
                    Date = selectedDate,
                    Notes = notes,
                    IsCompleted = false
                };
                activities.Add(newActivity);
            }
            else
            {
                // Find and update the existing activity by its unique Id
                PlannedActivity? existing = activities.Find(a => a.Id == EditingActivity.Id);
                if (existing != null)
                {
                    existing.Title = title;
                    existing.LocationName = selectedCity.City;
                    existing.Latitude = selectedCity.Latitude;
                    existing.Longitude = selectedCity.Longitude;
                    existing.Date = selectedDate;
                    existing.Notes = notes;
                }
            }

            await SaveActivitiesAsync(activities);
            await Shell.Current.GoToAsync("..");
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("Error", $"Could not save activity: {ex.Message}", "OK");
        }
    }

    // Returns to the previous page without saving any changes
    private async void Cancel_Clicked(object? sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("..");
    }

    // Reads saved favourite cities from favourites.json safely
    private async Task<List<CityLocation>> LoadFavouriteCitiesAsync()
    {
        try
        {
            // First-run safety: return an empty list if no favourites file exists yet
            if (!File.Exists(FavouritesFilePath))
            {
                return new List<CityLocation>();
            }

            string json = await File.ReadAllTextAsync(FavouritesFilePath);
            return JsonSerializer.Deserialize<List<CityLocation>>(json) ?? new List<CityLocation>();
        }
        catch
        {
            // Return an empty list if the JSON is corrupted so the app never crashes
            return new List<CityLocation>();
        }
    }

    // Reads all saved activities from activities.json safely
    public static async Task<List<PlannedActivity>> LoadActivitiesAsync()
    {
        try
        {
            if (!File.Exists(ActivitiesFilePath))
            {
                return new List<PlannedActivity>();
            }

            string json = await File.ReadAllTextAsync(ActivitiesFilePath);
            return JsonSerializer.Deserialize<List<PlannedActivity>>(json) ?? new List<PlannedActivity>();
        }
        catch
        {
            // Return an empty list if the JSON is corrupted so the app never crashes
            return new List<PlannedActivity>();
        }
    }

    // Serializes and writes the updated activities list to activities.json
    public static async Task SaveActivitiesAsync(List<PlannedActivity> activities)
    {
        JsonSerializerOptions options = new JsonSerializerOptions { WriteIndented = true };
        string json = JsonSerializer.Serialize(activities, options);
        await File.WriteAllTextAsync(ActivitiesFilePath, json);
    }
}