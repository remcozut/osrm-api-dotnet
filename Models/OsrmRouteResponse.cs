using System.Text.Json.Serialization;

public class OsrmRouteResponse
{
    [JsonPropertyName("code")]
    public string Code { get; set; } = "Ok";
    [JsonPropertyName("routes")]
    public OsrmRoute[] Routes { get; set; } = System.Array.Empty<OsrmRoute>();
    [JsonPropertyName("waypoints")]
    public OsrmWaypoint[] Waypoints { get; set; } = System.Array.Empty<OsrmWaypoint>();
}

public class OsrmRoute
{
    [JsonPropertyName("geometry")]
    public string Geometry { get; set; } = "";
    [JsonPropertyName("legs")]
    public OsrmLeg[] Legs { get; set; } = System.Array.Empty<OsrmLeg>();
    [JsonPropertyName("distance")]
    public double Distance { get; set; }
    [JsonPropertyName("duration")]
    public double Duration { get; set; }
    [JsonPropertyName("weight")]
    public double Weight { get; set; }
    [JsonPropertyName("weight_name")]
    public string WeightName { get; set; } = "";
}

public class OsrmLeg
{
    [JsonPropertyName("summary")]
    public string Summary { get; set; } = "";
    [JsonPropertyName("steps")]
    public OsrmStep[] Steps { get; set; } = System.Array.Empty<OsrmStep>();
    [JsonPropertyName("distance")]
    public double Distance { get; set; }
    [JsonPropertyName("duration")]
    public double Duration { get; set; }
    [JsonPropertyName("annotation")]
    public OsrmAnnotation? Annotation { get; set; }
}

public class OsrmStep
{
    [JsonPropertyName("geometry")]
    public string Geometry { get; set; } = "";
    [JsonPropertyName("maneuver")]
    public OsrmManeuver Maneuver { get; set; } = new();
    [JsonPropertyName("mode")]
    public string Mode { get; set; } = "";
    [JsonPropertyName("driving_side")]
    public string DrivingSide { get; set; } = "";
    [JsonPropertyName("name")]
    public string Name { get; set; } = "";
    [JsonPropertyName("distance")]
    public double Distance { get; set; }
    [JsonPropertyName("duration")]
    public double Duration { get; set; }
}

public class OsrmManeuver
{
    [JsonPropertyName("location")]
    public double[] Location { get; set; } = System.Array.Empty<double>();
    [JsonPropertyName("bearing_before")]
    public double BearingBefore { get; set; }
    [JsonPropertyName("bearing_after")]
    public double BearingAfter { get; set; }
    [JsonPropertyName("type")]
    public string Type { get; set; } = "";
    [JsonPropertyName("modifier")]
    public string? Modifier { get; set; }
    [JsonPropertyName("exit")]
    public int? Exit { get; set; }
}