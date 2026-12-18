using System.Text.Json.Serialization;

namespace CAPI_CORE.Storage.Files;

/// <summary>
/// Shape of an estimate already validated in the save file written and read by <see cref="GameStorage"/>.
/// The JSON names are in French to match the backlog format documented in the README.
/// </summary>
/// <remarks>
/// Author: Valentin Perroux
/// </remarks>
public class EstimateFile
{
    /// <summary>
    /// Gets or sets the identifier of the estimated feature.
    /// </summary>
    [JsonPropertyName("id")]
    public string? FeatureId { get; set; }

    /// <summary>
    /// Gets or sets the difficulty retained for the feature.
    /// </summary>
    [JsonPropertyName("difficulte")]
    public int? Difficulty { get; set; }
}
