using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text.Json.Serialization;
namespace WeatherAppTutorial;

// Implements INotifyPropertyChanged so the UI updates
public class CityLocation : INotifyPropertyChanged
{ 
    private bool _isFavorite;
    //public properties
    public string City { get; set; } = ""; //Inicial value to avoid null reference exceptions
    public double Latitude { get; set; }
    public double Longitude { get; set; }
    public string Country { get; set; } = "";

    // UI-only state
    //JsonIgnore attribute to prevent serialization of the IsFavorite property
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
                OnPropertyChanged(nameof(StarIcon)); // Notify that IsFavorite has changed

            }
        }
    }
    // Derived UI property: updates automatically whenever IsFavorite changes
    [JsonIgnore]
    public string StarIcon => IsFavorite ? "★" : "☆";

    //empty constructor
    public CityLocation()
    {
    }

    // Convenience constructor used to populate the predefined city list
    public CityLocation(string city, string country,double latitude, double longitude)
    {
        City = city;
        Country = country;
        Latitude = latitude;
        Longitude = longitude;
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    // Triggers the UI refresh for the specific property that changed
   protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
    
}


