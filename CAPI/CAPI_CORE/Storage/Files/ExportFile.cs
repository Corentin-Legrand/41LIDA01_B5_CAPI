using System.Text.Json.Serialization;

namespace CAPI_CORE.Storage.Files;

/// <summary>
/// The content of the export file: the rule of the game and every estimated feature. JSON keys are in French, like the backlog format documented in the README.
/// </summary>
/// <remarks>
/// Author: Valentin Perroux
/// </remarks>
internal class ExportFile
{
    [JsonPropertyName("regle")]
    public string? Rule { get; set; }

    [JsonPropertyName("fonctionnalites")]
    public List<EstimatedFeatureFile>? Features { get; set; }
}
