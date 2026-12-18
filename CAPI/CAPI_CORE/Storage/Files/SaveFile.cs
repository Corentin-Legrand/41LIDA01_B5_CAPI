using System.Text.Json.Serialization;

namespace CAPI_CORE.Storage.Files;

/// <summary>
/// Shape of the save file written by <see cref="GameStorage"/> on a coffee break and read to resume the game.
/// The JSON names are in French to match the backlog format documented in the README.
/// </summary>
/// <remarks>
/// Author: Valentin Perroux
/// </remarks>
public class SaveFile
{
    /// <summary>
    /// Gets or sets the name of the rule chosen for the game, such as "strict" or "mediane".
    /// </summary>
    [JsonPropertyName("regle")]
    public string? Rule { get; set; }

    /// <summary>
    /// Gets or sets the nicknames of the players, in the order they vote.
    /// </summary>
    [JsonPropertyName("joueurs")]
    public List<string>? Players { get; set; }

    /// <summary>
    /// Gets or sets the features of the backlog, in the order they are voted on.
    /// </summary>
    [JsonPropertyName("fonctionnalites")]
    public List<FeatureFile>? Features { get; set; }

    /// <summary>
    /// Gets or sets the estimates already validated, in the order of the backlog.
    /// </summary>
    [JsonPropertyName("estimations")]
    public List<EstimateFile>? Estimates { get; set; }

    /// <summary>
    /// Gets or sets the identifier of the feature being voted on when the game was saved.
    /// </summary>
    [JsonPropertyName("fonctionnaliteCourante")]
    public string? CurrentFeatureId { get; set; }
}
