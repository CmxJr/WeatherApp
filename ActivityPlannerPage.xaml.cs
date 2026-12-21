using System.Collections.ObjectModel;
using System.Globalization;
using System.Net.Http; //HttpClient
using System.Text.Json;

namespace WeatherAppTutorial;
public partial class ActivityPlannerPage : ContentPage
{
   //Shared cache, stores cities info for 16days (lat and long) and time downloaded
    private static readonly Dictionary<string, (string Json, DateTime SavedAt)> _cityForecastCache = new();
    //Delete cache in 30min
    private static readonly TimeSpan CacheDuration = TimeSpan.FromMinutes(30);

    // Lista observável ligada diretamente ao CollectionView do XAML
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

    private async void BTNNewActivity_Clicked(object? sender, EventArgs e)
	{
		await Shell.Current.GoToAsync(nameof(ActivityEditPage)); //editActivityPage
	}

    private async void EditActivity_Clicked(object? sender, EventArgs e)
{
    if (sender is Button btn && btn.CommandParameter is PlannedActivity selectedActivity)
    {
        var navParams = new Dictionary<string, object>
        {
            { "Activity", selectedActivity }
        };
        await Shell.Current.GoToAsync(nameof(ActivityEditPage), navParams);
    }
}
    //task = async void
    private async Task RefreshActivitiesAsync()
        {
            //clean old activities
            _activities.Clear();
            //load PlannedActivity from disc(using LoadActivitiesAsync), adding to a new list activities
            List<PlannedActivity> saved = await ActivityEditPage.LoadActivitiesAsync();

            // Add new activities on screen
            foreach (PlannedActivity activity in saved.OrderBy(a => a.Date))
            {
                _activities.Add(activity);
            }
            //Add one card for each activity
            foreach (PlannedActivity activity in _activities)
            {
                var (message, bgColor) = await GetWeatherSummaryAsync(activity);
                activity.WeatherSummary = message;
                activity.WeatherBgColor = bgColor;
            }
        }

    private async Task<(string Message, string BgColor)> GetWeatherSummaryAsync(PlannedActivity activity)
    {
        //today - activity date (remaining)
        int daysAhead = (activity.Date.Date - DateTime.Today).Days;

        if (daysAhead < 0)
        {
            return ("Past date • Forecast unavailable", "#E2E6F3");
        }

        if (daysAhead > 15)
        {
            return ("More than 15 days away • Forecast unavailable", "#FFF3CD");
        }
        //data API format
        string dateStr = activity.Date.ToString("yyyy-MM-dd");
        //convert to text (. instead ,)
        string latStr = activity.Latitude.ToString(CultureInfo.InvariantCulture);
        string lonStr = activity.Longitude.ToString(CultureInfo.InvariantCulture);
        //cache key (so i can reuse the cache for differents activitys/same location)
        string cityKey = $"{latStr},{lonStr}";

        try
        {
            string json;
            //Only calls API if this city isnt on the cache or expired and check 30min duration
            if (_cityForecastCache.TryGetValue(cityKey, out var cached) &&
                (DateTime.Now - cached.SavedAt) < CacheDuration)
            {
                //if true reuse cache
                json = cached.Json;
            }
            else
            {
                //call API
                string url =
                    $"https://api.open-meteo.com/v1/forecast?latitude={latStr}&longitude={lonStr}" +
                    "&daily=temperature_2m_max,temperature_2m_min,precipitation_probability_max,wind_speed_10m_max" +
                    "&timezone=auto&forecast_days=16";
                //global HttpClient
                json = await App.Http.GetStringAsync(url);
                //salve on the dictionary
                _cityForecastCache[cityKey] = (json, DateTime.Now);
            }
        //Text JSON - "using" for cleaning later
        using JsonDocument doc = JsonDocument.Parse(json);
        JsonElement daily = doc.RootElement.GetProperty("daily");
        var times = daily.GetProperty("time").EnumerateArray().Select(t => t.GetString()).ToList();
        
        //Search position of time inside Activity
        int idx = times.IndexOf(dateStr);
        if (idx < 0)
            return ("Forecast not found for this date", "#E2E6F3");
        //Using idx, read MaxTemp,MinTemp, RainChance and Wind
        double maxTemp = daily.GetProperty("temperature_2m_max")[idx].GetDouble();
        double minTemp = daily.GetProperty("temperature_2m_min")[idx].GetDouble();
        int rainChance = daily.GetProperty("precipitation_probability_max")[idx].GetInt32();
        double windMax = daily.GetProperty("wind_speed_10m_max")[idx].GetDouble();
        //message Using FormatTemp Function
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


    private async void DeleteActivity_Clicked(object? sender, EventArgs e)
    {
        if (sender is Button btn && btn.CommandParameter is PlannedActivity selectedActivity)
        {
            bool confirm = await DisplayAlertAsync(
                "Delete Activity",
                $"Remove \"{selectedActivity.Title}\"?",
                "Yes",
                "Cancel");

            if (!confirm)
            {
                return;
            }

            List<PlannedActivity> saved = await ActivityEditPage.LoadActivitiesAsync();
            saved.RemoveAll(a => a.Id == selectedActivity.Id);
            await ActivityEditPage.SaveActivitiesAsync(saved);

            _activities.Remove(selectedActivity);
        }
    }

private async void CompleteCheck_CheckedChanged(object? sender, CheckedChangedEventArgs e)
    {
        if (sender is CheckBox check && check.BindingContext is PlannedActivity activity)
        {
            // Evita salvar no disco sem necessidade quando o CollectionView carrega os cards
            if (activity.IsCompleted == e.Value)
                return;

            activity.IsCompleted = e.Value;
            await SaveUpdatedActivityAsync(activity);
        }
    }
   
}