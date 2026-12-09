namespace WeatherAppTutorial;

public class WeatherData
{
    public CurrentWeather? current { get; set; }
    public DailyWeather? daily { get; set; }
}

public class CurrentWeather
{
    public double temperature_2m { get; set; }
    public int relative_humidity_2m { get; set; }
    public double apparent_temperature { get; set; }
    public double precipitation { get; set; }
    public int weather_code { get; set; }
    public double wind_speed_10m { get; set; }
}

public class DailyWeather
{
    public List<string> time { get; set; }= [];
    public List<int> weather_code { get; set; }= [];
    public List<double> temperature_2m_max { get; set; }= [];
    public List<double> temperature_2m_min { get; set; }= [];
    public List<int> precipitation_probability_max { get; set; }= [];
    public List<double> wind_speed_10m_max { get; set; }= [];
}