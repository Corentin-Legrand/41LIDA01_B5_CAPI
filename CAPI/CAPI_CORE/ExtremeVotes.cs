namespace CAPI_CORE;

/// <summary>
/// Finds, among the cards revealed in a round, those carrying the lowest and the highest values,
/// so that the players at the extremes can be designated. Cards carrying no value ("?", coffee) are ignored,
/// and no card is at an extreme when every value played is the same.
/// </summary>
/// <remarks>
/// Author: Corentin Legrand
/// </remarks>
public class ExtremeVotes
{
    private readonly int? lowestValue;
    private readonly int? highestValue;

    /// <summary>
    /// Initializes a new <see cref="ExtremeVotes"/> from the cards revealed in a round.
    /// </summary>
    /// <param name="votes">The cards revealed in the round, one per player.</param>
    public ExtremeVotes(IReadOnlyList<Card> votes)
    {
        lowestValue = votes.Min(card => card.Value);
        highestValue = votes.Max(card => card.Value);
    }

    private bool HasDifferentValues
    {
        get { return lowestValue != highestValue; }
    }

    /// <summary>
    /// Gets the position of the given card among the values played in the round.
    /// </summary>
    /// <param name="card">A card revealed in the round.</param>
    /// <returns>
    /// <see cref="VoteExtreme.Lowest"/> or <see cref="VoteExtreme.Highest"/> when the card carries the lowest
    /// or the highest of different values; otherwise <see cref="VoteExtreme.None"/>.
    /// </returns>
    public VoteExtreme GetExtreme(Card card)
    {
        VoteExtreme extreme = VoteExtreme.None;

        if (HasDifferentValues && card.Value == lowestValue)
        {
            extreme = VoteExtreme.Lowest;
        }
        else if (HasDifferentValues && card.Value == highestValue)
        {
            extreme = VoteExtreme.Highest;
        }

        return extreme;
    }
}
