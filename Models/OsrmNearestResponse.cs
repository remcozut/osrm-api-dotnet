using System.Text.Json.Serialization;

public class OsrmNearestResponse
{
    [JsonPropertyName("code")]
    public string Code { get; set; } = "Ok";
    [JsonPropertyName("waypoints")]
    public OsrmWaypoint[] Waypoints { get; set; } = System.Array.Empty<OsrmWaypoint>();
}