namespace CAPI_CORE.Rules;

/// <summary>
/// Median rule: the feature is validated with the middle card of the sorted votes.
/// With an even number of votes, the higher of the two middle cards is retained.
/// </summary>
/// <remarks>
/// Author: Valentin Perroux
/// </remarks>
public class MedianRule : IValidationRule
{
    /// <inheritdoc />
    public string Name
    {
        get { return ValidationRules.MedianRuleName; }
    }

    /// <summary>
    /// Validates the votes with the middle card of the sorted votes. The rule engine applies it from the second
    /// round onwards only (row 3 of the decision table: the first round requires unanimity).
    /// With an odd number of votes, the middle card is retained (row 5: 3, 5, 8 gives 5).
    /// With an even number of votes, the higher of the two middle cards is retained so that the feature is not
    /// underestimated (row 7 and decision D-03: 5, 5, 8, 8 gives 8, not the average 6.5, which is not a card).
    /// </summary>
    /// <param name="votes">The cards revealed in the round: at least one, all carrying a value
    /// ("?" and coffee cards are handled by the rule engine before).</param>
    /// <returns><see cref="VoteOutcome.Validated"/> with the median card: from the second round, the median rule always validates.</returns>
    public VoteResult Evaluate(IReadOnlyList<Card> votes)
    {
        List<Card> sorted = votes.OrderBy(card => card.Value).ToList();
        // Count / 2 is the middle index for an odd count and the higher middle index for an even count.
        return new VoteResult(VoteOutcome.Validated, sorted[sorted.Count / 2]);
    }
}
