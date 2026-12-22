using System.Collections.ObjectModel;
using System.Globalization;
using System.Text.Json;

namespace WeatherAppTutorial;

public partial class ActivityPlannerPage : ContentPage
{
    // Shared cache storing 16-day forecast JSON per location ("lat,lon") and download time
    private static readonly Dictionary<string, (string Json, DateTime SavedAt)> _cityForecastCache = new();
    private static readonly TimeSpan CacheDuration = TimeSpan.FromMinutes(30);

    // Observable list bound directly to the CollectionView
    private readonly ObservableCollection<PlannedActivity> _activities = new();

    public ActivityPlannerPage()
    {
        InitializeComponent();
        ActivitiesCollection.ItemsSource = _activities;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await RefreshActivitiesAsync();
    }

    // Opens the editor page to create a new activity
    private async void BTNNewActivity_Clicked(object? sender, EventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(ActivityEditPage));
    }

    // Opens the editor page passing the selected activity as a navigation parameter
    private async void EditActivity_Clicked(object? sender, EventArgs e)
    {
        if (sender is Button btn && btn.BindingContext is PlannedActivity selectedActivity)
        {
            var navParams = new Dictionary<string, object>
            {
                { "Activity", selectedActivity }
            };
            await Shell.Current.GoToAsync(nameof(ActivityEditPage), navParams);
        }
    }

    // Reloads activities from disk, sorts by date, and populates each weather summary
    private async Task RefreshActivitiesAsync()
    {
        _activities.Clear();
        List<PlannedActivity> saved = await ActivityEditPage.LoadActivitiesAsync();

        foreach (PlannedActivity activity in saved.OrderBy(a => a.Date))
        {
            _activities.Add(activity);
        }

        foreach (PlannedActivity activity in _activities)
        {
            var (message, bgColor) = await GetWeatherSummaryAsync(activity);
            activity.WeatherSummary = message;
            activity.WeatherBgColor = bgColor;
        }
    }

    // Fetches (or reuses cached) 16-day forecast data and builds the status badge for an activity
    private async Task<(string Message, string BgColor)> GetWeatherSummaryAsync(PlannedActivity activity)
    {
        //today - activity date (remaining)
        int daysAhead = (activity.Date.Date - DateTime.Today).Days;

        if (daysAhead < 0)
            return ("Past date • Forecast unavailable", "#E2E6F3");

        if (daysAhead > 15)
            return ("More than 15 days away • Forecast unavailable", "#FFF3CD");

        string dateStr = activity.Date.ToString("yyyy-MM-dd");
        //convert to text (. instead ,)
        string latStr = activity.Latitude.ToString(CultureInfo.InvariantCulture);
        string lonStr = activity.Longitude.ToString(CultureInfo.InvariantCulture);
        //cache key (so i can reuse the cache for differents activitys/same location)
        string cityKey = $"{latStr},{lonStr}";

        try
        {
            string json;

            // Reuse cached forecast if it exists and is less than 30 minutes old
            if (_cityForecastCache.TryGetValue(cityKey, out var cached) &&
                (DateTime.Now - cached.SavedAt) < CacheDuration)
            {
                json = cached.Json;
            }
            else
            {
                string url =
                    $"https://api.open-meteo.com/v1/forecast?latitude={latStr}&longitude={lonStr}" +
                    "&daily=temperature_2m_max,temperature_2m_min,precipitation_probability_max,wind_speed_10m_max" +
                    "&timezone=auto&forecast_days=16";

                json = await App.Http.GetStringAsync(url);
                _cityForecastCache[cityKey] = (json, DateTime.Now);
            }

            // Parse the JSON response and find the index matching the activity date
            using JsonDocument doc = JsonDocument.Parse(json);
            JsonElement daily = doc.RootElement.GetProperty("daily");
            var times = daily.GetProperty("time").EnumerateArray().Select(t => t.GetString()).ToList();

            int idx = times.IndexOf(dateStr);
            if (idx < 0)
                return ("Forecast not found for this date", "#E2E6F3");

            double maxTemp = daily.GetProperty("temperature_2m_max")[idx].GetDouble();
            double minTemp = daily.GetProperty("temperature_2m_min")[idx].GetDouble();
            int rainChance = daily.GetProperty("precipitation_probability_max")[idx].GetInt32();
            double windMax = daily.GetProperty("wind_speed_10m_max")[idx].GetDouble();

            string summary = $"Max {App.FormatTemp(maxTemp)} / Min {App.FormatTemp(minTemp)} • Rain {rainChance}% • Wind {windMax:0} km/h";

            if (rainChance >= 60)
                return ($"⚠️ {summary} — High rain risk", "#FFD6D6");
            if (windMax >= 35)
                return ($"💨 {summary} — Strong wind", "#FFE8CC");

            return ($"☀️ {summary}", "#D4EDDA");
        }
        catch
        {
            return ("Could not load forecast (check internet)", "#E2E6F3");
        }
    }

    // Persists the updated completion state of a single activity to disk
    private async Task SaveUpdatedActivityAsync(PlannedActivity updated)
    {
        List<PlannedActivity> activities = await ActivityEditPage.LoadActivitiesAsync();
        PlannedActivity? existing = activities.Find(a => a.Id == updated.Id);
        if (existing != null)
        {
            existing.IsCompleted = updated.IsCompleted;
            await ActivityEditPage.SaveActivitiesAsync(activities);
        }
    }

    // Asks for confirmation, removes the activity from disk, and updates the list
    private async void DeleteActivity_Clicked(object? sender, EventArgs e)
    {
        if (sender is Button btn && btn.BindingContext is PlannedActivity selectedActivity)
        {
            bool confirm = await DisplayAlertAsync(
                "Delete Activity",
                $"Remove \"{selectedActivity.Title}\"?",
                "Yes",
                "Cancel");

            if (!confirm)
                return;

            List<PlannedActivity> saved = await ActivityEditPage.LoadActivitiesAsync();
            saved.RemoveAll(a => a.Id == selectedActivity.Id);
            await ActivityEditPage.SaveActivitiesAsync(saved);

            _activities.Remove(selectedActivity);
        }
    }

    // Saves completion status when the user checks or unchecks an activity
    // Note: XAML CheckBox must use Mode=OneWay so IsCompleted isn't updated before this runs
    private async void CompleteCheck_CheckedChanged(object? sender, CheckedChangedEventArgs e)
    {
        if (sender is CheckBox check && check.BindingContext is PlannedActivity activity)
        {
            // Ignore initial binding updates when the CollectionView loads the cards
            if (activity.IsCompleted == e.Value)
                return;

            activity.IsCompleted = e.Value;
            await SaveUpdatedActivityAsync(activity);
        }
    }
}