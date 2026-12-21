namespace WeatherAppTutorial;

public class PlannedActivity
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string Title { get; set; } = string.Empty;
    public string LocationName { get; set; } = string.Empty;
    public DateTime Date { get; set; } = DateTime.Today;
    public string Notes { get; set; } = string.Empty;
    public bool IsCompleted { get; set; } = false;

    public double Latitude { get; set; }
    public double Longitude { get; set; }
}