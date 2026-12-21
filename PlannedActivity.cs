using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text.Json.Serialization;
namespace WeatherAppTutorial;

public class PlannedActivity : INotifyPropertyChanged
{
    private bool _isCompleted;
    private string _weatherSummary =  "Loading forecast...";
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
                OnPropertyChanged(nameof(CardBgColor));
                OnPropertyChanged(nameof(TitleDecorations));
                OnPropertyChanged(nameof(TitleOpacity));
            }
        }
    }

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
    public Color CardBgColor => IsCompleted ? Color.FromArgb("#E2E6F3") : Colors.White;

    [JsonIgnore]
    public TextDecorations TitleDecorations =>
        IsCompleted ? TextDecorations.Strikethrough : TextDecorations.None;

    [JsonIgnore]
    public double TitleOpacity => IsCompleted ? 0.6 : 1.0;

    public event PropertyChangedEventHandler? PropertyChanged;

    protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
    
