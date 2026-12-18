using System.Text.Json.Serialization;

namespace CAPI_CORE.Storage.Files;

/// <summary>
/// Shape of the backlog file read by <see cref="BacklogStorage"/>.
/// The JSON names are in French, as documented in the README.
/// </summary>
/// <remarks>
/// Author: Valentin Perroux
/// </remarks>
public class BacklogFile
{
    /// <summary>
    /// Gets or sets the name of the estimated project, or <see langword="null"/> when none is provided.
    /// </summary>
    [JsonPropertyName("projet")]
    public string? Project { get; set; }

    /// <summary>
    /// Gets or sets the features to estimate, in the order they are voted on.
    /// </summary>
    [JsonPropertyName("fonctionnalites")]
    public List<FeatureFile>? Features { get; set; }
}
