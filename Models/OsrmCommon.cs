using System.Text.Json.Serialization;

public class OsrmWaypoint
{
    [JsonPropertyName("name")]
    public string Name { get; set; } = "";
    [JsonPropertyName("location")]
    public double[] Location { get; set; } = System.Array.Empty<double>();
    [JsonPropertyName("hint")]
    public string? Hint { get; set; }
}

public class OsrmAnnotation
{
    [JsonPropertyName("distance")]
    public double[] Distance { get; set; } = System.Array.Empty<double>();
    [JsonPropertyName("duration")]
    public double[] Duration { get; set; } = System.Array.Empty<double>();
    [JsonPropertyName("nodes")]
    public long[] Nodes { get; set; } = System.Array.Empty<long>();
}