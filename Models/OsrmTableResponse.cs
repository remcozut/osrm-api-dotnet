using System.Text.Json.Serialization;

public class OsrmTableResponse
{
    [JsonPropertyName("code")]
    public string Code { get; set; } = "Ok";
    [JsonPropertyName("durations")]
    public double[][] Durations { get; set; } = System.Array.Empty<double[]>();
    [JsonPropertyName("distances")]
    public double[][]? Distances { get; set; }
    [JsonPropertyName("sources")]
    public OsrmWaypoint[]? Sources { get; set; }
    [JsonPropertyName("destinations")]
    public OsrmWaypoint[]? Destinations { get; set; }
}