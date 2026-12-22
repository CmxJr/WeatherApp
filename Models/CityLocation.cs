using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text.Json.Serialization;

namespace WeatherAppTutorial;

// Model for a city location; implements INotifyPropertyChanged so the UI updates automatically
public class CityLocation : INotifyPropertyChanged
{
    private bool _isFavorite;

    public string City { get; set; } = ""; // Initial value to avoid null reference warnings
    public double Latitude { get; set; }
    public double Longitude { get; set; }
    public string Country { get; set; } = "";

    // UI-only state; excluded from JSON serialization
    [JsonIgnore]
    public bool IsFavorite
    {
        get => _isFavorite;
        set
        {
            if (_isFavorite != value)
            {
                _isFavorite = value;
                // Notify XAML bindings that both IsFavorite and StarIcon need to refresh
                OnPropertyChanged();
                OnPropertyChanged(nameof(StarIcon));
            }
        }
    }

    // Derived UI property that updates whenever IsFavorite changes
    [JsonIgnore]
    public string StarIcon => IsFavorite ? "★" : "☆";

    // Parameterless constructor required for JSON deserialization
    public CityLocation()
    {
    }

    // Convenience constructor used to populate the predefined city list
    public CityLocation(string city, string country, double latitude, double longitude)
    {
        City = city;
        Country = country;
        Latitude = latitude;
        Longitude = longitude;
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    // Triggers a UI refresh for the property that changed
    protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}