using System.Text.Json.Serialization;

namespace CAPI_CORE.Storage.Files;

/// <summary>
/// A feature of the backlog, as written in the save file. JSON keys are in French, like the backlog format documented in the README.
/// </summary>
/// <remarks>
/// Author: Valentin Perroux
/// </remarks>
internal class FeatureFile
{
    [JsonPropertyName("id")]
    public string? Id { get; set; }

    [JsonPropertyName("titre")]
    public string? Title { get; set; }

    [JsonPropertyName("description")]
    public string? Description { get; set; }
}
