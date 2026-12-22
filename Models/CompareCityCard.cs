namespace WeatherAppTutorial;

// Model for a single favorite city card in the comparison view
public class CompareCityCard
{
    public string CityName { get; set; } = "";
    public string Description { get; set; } = "";
    public string CurrentTemp { get; set; } = "";
    public List<ForecastRow> ForecastRows { get; set; } = new();
}