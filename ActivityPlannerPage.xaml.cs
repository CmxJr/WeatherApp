using System.Globalization;
using System.Net.Http;
using System.Text.Json;
namespace WeatherAppTutorial;
public partial class ActivityPlannerPage : ContentPage
{
    private static readonly HttpClient _httpClient = new();
    //avoid calling API repetitively
    private readonly Dictionary<string, (string Message,string Bgcolor)> _forecastCache = new();
    public ActivityPlannerPage()
    {
        InitializeComponent();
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
    private async Task RefreshActivitiesAsync()
        {
            ActivitiesContainer.Children.Clear();

            List<PlannedActivity> activities = await ActivityEditPage.LoadActivitiesAsync();

            // Newer dates  first
            activities = activities.OrderBy(a => a.Date).ToList();

            EmptyStateLabel.IsVisible = activities.Count == 0;

            foreach (PlannedActivity activity in activities)
            {
                View card = await BuildActivityCardAsync(activity);
                ActivitiesContainer.Children.Add(card);
            }
        }

    private async Task<View> BuildActivityCardAsync(PlannedActivity activity)
    {
        // Container with shadow
        Grid wrapper = new Grid();

        BoxView shadow = new BoxView
        {
            Color = Color.FromArgb("#1B1F3B"),
            TranslationX = 5,
            TranslationY = 5
        };

        Border cardBorder = new Border
        {
            Stroke = Color.FromArgb("#1B1F3B"),
            StrokeThickness = 3,
            BackgroundColor = activity.IsCompleted
                ? Color.FromArgb("#E2E6F3")
                : Colors.White,
            Padding = new Thickness(14)
        };

        VerticalStackLayout content = new VerticalStackLayout { Spacing = 8 };

        // Done CheckBox + Title
        Grid headerGrid = new Grid
        {
            ColumnDefinitions =
            {
                new ColumnDefinition { Width = GridLength.Auto },
                new ColumnDefinition { Width = GridLength.Star }
            },
            ColumnSpacing = 8
        };

        CheckBox completeCheck = new CheckBox
        {
            IsChecked = activity.IsCompleted,
            Color = Color.FromArgb("#1B1F3B"),
            VerticalOptions = LayoutOptions.Center
        };

        Label titleLabel = new Label
        {
            Text = activity.Title,
            FontFamily = "PixelTitle",
            FontSize = 18,
            TextColor = Color.FromArgb("#1B1F3B"),
            TextDecorations = activity.IsCompleted
                ? TextDecorations.Strikethrough
                : TextDecorations.None,
            Opacity = activity.IsCompleted ? 0.6 : 1.0,
            VerticalOptions = LayoutOptions.Center
        };

        completeCheck.CheckedChanged += async (s, e) =>
        {
            activity.IsCompleted = e.Value;
            titleLabel.TextDecorations = e.Value
                ? TextDecorations.Strikethrough
                : TextDecorations.None;
            titleLabel.Opacity = e.Value ? 0.6 : 1.0;
            cardBorder.BackgroundColor = e.Value
                ? Color.FromArgb("#E2E6F3")
                : Colors.White;

            await SaveUpdatedActivityAsync(activity);
        };

        headerGrid.Add(completeCheck, 0, 0);
        headerGrid.Add(titleLabel, 1, 0);
        content.Children.Add(headerGrid);

        // --- Linha 2: Data e Local ---
        content.Children.Add(new Label
        {
            Text = $"{activity.Date:dd/MM/yyyy}  •  {activity.LocationName}",
            FontFamily = "PixelText",
            FontSize = 16,
            TextColor = Color.FromArgb("#1B1F3B")
        });

        // --- Linha 3: Notas (só aparece se houver) ---
        if (!string.IsNullOrWhiteSpace(activity.Notes))
        {
            content.Children.Add(new Label
            {
                Text = activity.Notes,
                FontFamily = "PixelText",
                FontSize = 15,
                TextColor = Color.FromArgb("#4A5070")
            });
        }

        // --- Linha 4: Alerta / Status do Clima ---
        content.Children.Add(await BuildWeatherAlertBadgeAsync(activity));

        // --- Linha 5: Botões EDIT e DELETE ---
        HorizontalStackLayout actionsRow = new HorizontalStackLayout
        {
            Spacing = 10,
            Margin = new Thickness(0, 6, 0, 0)
        };

        Button editButton = new Button
        {
            Text = "EDIT",
            FontFamily = "PixelText",
            FontSize = 16,
            BackgroundColor = Color.FromArgb("#FFEFC144"),
            TextColor = Color.FromArgb("#1B1F3B"),
            BorderColor = Color.FromArgb("#1B1F3B"),
            BorderWidth = 2,
            CornerRadius = 0,
            Padding = new Thickness(16, 4),
            CommandParameter = activity
        };
        editButton.Clicked += EditActivity_Clicked;

        Button deleteButton = new Button
        {
            Text = "DELETE",
            FontFamily = "PixelText",
            FontSize = 16,
            BackgroundColor = Color.FromArgb("#FF9191E7"),
            TextColor = Color.FromArgb("#1B1F3B"),
            BorderColor = Color.FromArgb("#1B1F3B"),
            BorderWidth = 2,
            CornerRadius = 0,
            Padding = new Thickness(16, 4),
            CommandParameter = activity
        };
        deleteButton.Clicked += DeleteActivity_Clicked;

        actionsRow.Children.Add(editButton);
        actionsRow.Children.Add(deleteButton);
        content.Children.Add(actionsRow);

        cardBorder.Content = content;
        wrapper.Children.Add(shadow);
        wrapper.Children.Add(cardBorder);

        return wrapper;
    }

    private async Task<Border>  BuildWeatherAlertBadgeAsync(PlannedActivity activity)
    {
        // TODO: Conecte aqui aos dados em cache da Open-Meteo (precipitação/vento) para activity.LocationName e activity.Date
        var (message, bgColor) = await GetWeatherSummaryAsync(activity);

        return new Border
        {
            Stroke = Color.FromArgb("#1B1F3B"),
            StrokeThickness = 2,
            BackgroundColor = Color.FromArgb(bgColor),
            Padding = new Thickness(10, 6),
            Content = new Label
            {
                Text = message,
                FontFamily = "PixelText",
                FontSize = 14,
                TextColor = Color.FromArgb("#1B1F3B")
            }
        };
    }

    private async Task<(string Message, string BgColor)> GetWeatherSummaryAsync(PlannedActivity activity)
    {
        
        int daysAhead = (activity.Date.Date - DateTime.Today).Days;

        if (daysAhead < 0)
        {
            return ("Past date • Forecast unavailable", "#E2E6F3");
        }

        if (daysAhead > 15)
        {
            return ("More than 15 days away • Forecast unavailable", "#FFF3CD");
        }

        string dateStr = activity.Date.ToString("yyyy-MM-dd");
        string latStr = activity.Latitude.ToString(CultureInfo.InvariantCulture);
        string lonStr = activity.Longitude.ToString(CultureInfo.InvariantCulture);
        string cacheKey = $"{latStr},{lonStr}_{dateStr}";

        if (_forecastCache.TryGetValue(cacheKey, out var cached))
            return cached;

        try
        {
            string url =
            $"https://api.open-meteo.com/v1/forecast?latitude={latStr}&longitude={lonStr}" +
            "&daily=temperature_2m_max,temperature_2m_min,precipitation_probability_max,wind_speed_10m_max" +
            "&timezone=auto&forecast_days=16";

            string json = await _httpClient.GetStringAsync(url);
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

        string summary = $"Max {maxTemp:0}°C / Min {minTemp:0}°C • Rain {rainChance}% • Wind {windMax:0} km/h";

        (string Message, string BgColor) result;
        if (rainChance >= 60)
            result = ($"⚠️ {summary} — High rain risk", "#FFD6D6");
        else if (windMax >= 35)
            result = ($"💨 {summary} — Strong wind", "#FFE8CC");
        else
            result = ($"☀️ {summary}", "#D4EDDA");

        _forecastCache[cacheKey] = result;
        return result;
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

            List<PlannedActivity> activities = await ActivityEditPage.LoadActivitiesAsync();
            activities.RemoveAll(a => a.Id == selectedActivity.Id);
            await ActivityEditPage.SaveActivitiesAsync(activities);

            await RefreshActivitiesAsync();
        }
    }

   
}