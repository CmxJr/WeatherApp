using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text.Json.Serialization;

namespace WeatherAppTutorial;

// Model for a single planned activity persisted in activities.json
// Implements INotifyPropertyChanged so UI updates automatically when values change
public class PlannedActivity : INotifyPropertyChanged
{
    private bool _isCompleted;
    private string _weatherSummary = "Loading forecast...";
    private string _weatherBgColor = "#E2E6F3";

    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string Title { get; set; } = string.Empty;
    public string LocationName { get; set; } = string.Empty;
    public DateTime Date { get; set; } = DateTime.Today;
    public string Notes { get; set; } = string.Empty;
    public double Latitude { get; set; }
    public double Longitude { get; set; }

    public bool IsCompleted
    {
        get => _isCompleted;
        set
        {
            if (_isCompleted != value)
            {
                _isCompleted = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(TitleDecorations));
            }
        }
    }

    // Properties marked with [JsonIgnore] are display-only and not saved to disk
    [JsonIgnore]
    public string WeatherSummary
    {
        get => _weatherSummary;
        set
        {
            if (_weatherSummary != value)
            {
                _weatherSummary = value;
                OnPropertyChanged();
            }
        }
    }

    [JsonIgnore]
    public string WeatherBgColor
    {
        get => _weatherBgColor;
        set
        {
            if (_weatherBgColor != value)
            {
                _weatherBgColor = value;
                OnPropertyChanged();
            }
        }
    }

    [JsonIgnore]
    public string DateAndLocation => $"{Date:dd/MM/yyyy}  •  {LocationName}";

    [JsonIgnore]
    public bool HasNotes => !string.IsNullOrWhiteSpace(Notes);

    [JsonIgnore]
    public TextDecorations TitleDecorations =>
        IsCompleted ? TextDecorations.Strikethrough : TextDecorations.None;

    public event PropertyChangedEventHandler? PropertyChanged;

    protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}