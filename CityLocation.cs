namespace WeatherAppTutorial;

public class CityLocation
{
    public string City { get; set; } = ""; //Inicial value to avoid null reference exceptions
    public double Latitude { get; set; }
    public double Longitude { get; set; }

    public CityLocation()
    {
    }

    public CityLocation(string city, double latitude, double longitude)
    {
        City = city;
        Latitude = latitude;
        Longitude = longitude;
    }
    
}


