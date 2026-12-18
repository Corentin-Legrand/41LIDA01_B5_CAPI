using System.Text.Json.Serialization;

namespace CAPI_CORE.Storage.Files;

/// <summary>
/// Shape of a backlog feature in the save file written and read by <see cref="GameStorage"/>.
/// The JSON names are in French to match the backlog format documented in the README.
/// </summary>
/// <remarks>
/// Author: Valentin Perroux
/// </remarks>
public class FeatureFile
{
    /// <summary>
    /// Gets or sets the identifier of the feature within the backlog.
    /// </summary>
    [JsonPropertyName("id")]
    public string? Id { get; set; }

    /// <summary>
    /// Gets or sets the title of the feature.
    /// </summary>
    [JsonPropertyName("titre")]
    public string? Title { get; set; }

    /// <summary>
    /// Gets or sets the detailed description of the feature, or <see langword="null"/> when none is provided.
    /// </summary>
    [JsonPropertyName("description")]
    public string? Description { get; set; }
}
