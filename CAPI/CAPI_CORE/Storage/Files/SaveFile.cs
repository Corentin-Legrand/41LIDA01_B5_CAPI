using System.Text.Json.Serialization;

namespace CAPI_CORE.Storage.Files;

/// <summary>
/// The content of the save file written on a coffee break. JSON keys are in French, like the backlog format documented in the README.
/// </summary>
/// <remarks>
/// Author: Valentin Perroux
/// </remarks>
internal class SaveFile
{
    [JsonPropertyName("regle")]
    public string? Rule { get; set; }

    [JsonPropertyName("joueurs")]
    public List<string>? Players { get; set; }

    [JsonPropertyName("fonctionnalites")]
    public List<FeatureFile>? Features { get; set; }

    [JsonPropertyName("estimations")]
    public List<EstimateFile>? Estimates { get; set; }

    [JsonPropertyName("fonctionnaliteCourante")]
    public string? CurrentFeatureId { get; set; }
}
