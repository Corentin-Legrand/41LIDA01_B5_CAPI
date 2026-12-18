using System.Text.Json.Serialization;

namespace CAPI_CORE.Storage.Files;

/// <summary>
/// The difficulty retained for a feature already estimated, as written in the save file. JSON keys are in French, like the backlog format documented in the README.
/// </summary>
/// <remarks>
/// Author: Valentin Perroux
/// </remarks>
internal class EstimateFile
{
    [JsonPropertyName("id")]
    public string? FeatureId { get; set; }

    [JsonPropertyName("difficulte")]
    public int? Difficulty { get; set; }
}
