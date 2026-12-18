namespace CAPI_CORE;

/// <summary>
/// Position of a revealed card among the values played in a round.
/// </summary>
/// <remarks>
/// Author: Corentin Legrand
/// </remarks>
public enum VoteExtreme
{
    /// <summary>The card is neither the lowest nor the highest value, or carries no value, or every value is the same.</summary>
    None,

    /// <summary>The card carries the lowest value played in the round.</summary>
    Lowest,

    /// <summary>The card carries the highest value played in the round.</summary>
    Highest
}
