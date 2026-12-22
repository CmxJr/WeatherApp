namespace WeatherAppTutorial;

// Model persisted to compare_cache.json (stores rendered cards + last refresh timestamp)
public class CompareCache
{
    public string LastUpdated { get; set; } = "";
    public List<CompareCityCard> Cards { get; set; } = new();
}