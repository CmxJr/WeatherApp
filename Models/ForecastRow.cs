namespace WeatherAppTutorial;

// Display model for a single row in the 5-day forecast table
public class ForecastRow
{
    public string DayName { get; set; } = "";
    public string TempRange { get; set; } = "";
    public string RainChance { get; set; } = "";
    public string WindSpeed { get; set; } = "";
}