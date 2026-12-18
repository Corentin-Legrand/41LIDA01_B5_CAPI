using System.Text.Json.Serialization;

namespace CAPI_CORE.Storage.Files;

/// <summary>
/// A feature and its estimated difficulty, as written in the export file. JSON keys are in French, like the backlog format documented in the README.
/// </summary>
/// <remarks>
/// Author: Valentin Perroux
/// </remarks>
internal class EstimatedFeatureFile
{
    [JsonPropertyName("id")]
    public string? Id { get; set; }

    [JsonPropertyName("titre")]
    public string? Title { get; set; }

    [JsonPropertyName("description")]
    public string? Description { get; set; }

    [JsonPropertyName("difficulte")]
    public int? Difficulty { get; set; }
}
