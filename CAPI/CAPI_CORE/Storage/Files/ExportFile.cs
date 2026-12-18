using System.Text.Json.Serialization;

namespace CAPI_CORE.Storage.Files;

/// <summary>
/// Shape of the export file written by <see cref="GameStorage"/> once every feature of the backlog is estimated.
/// The JSON names are in French to match the backlog format documented in the README.
/// </summary>
/// <remarks>
/// Author: Valentin Perroux
/// </remarks>
public class ExportFile
{
    /// <summary>
    /// Gets or sets the name of the rule chosen for the game, such as "strict" or "mediane".
    /// </summary>
    [JsonPropertyName("regle")]
    public string? Rule { get; set; }

    /// <summary>
    /// Gets or sets the estimated features, in the order they were voted on.
    /// </summary>
    [JsonPropertyName("fonctionnalites")]
    public List<EstimatedFeatureFile>? Features { get; set; }
}
