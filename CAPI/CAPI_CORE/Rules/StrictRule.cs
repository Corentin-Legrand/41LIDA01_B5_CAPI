namespace CAPI_CORE.Rules;

/// <summary>
/// Strict rule: the feature is validated only when every player played the same card.
/// </summary>
/// <remarks>
/// Author: Valentin Perroux
/// </remarks>
public class StrictRule : IValidationRule
{
    /// <inheritdoc />
    public string Name
    {
        get { return ValidationRules.StrictRuleName; }
    }

    /// <summary>
    /// Validates the votes only when every player played the same card (rows 1 and 2 of the decision table).
    /// The rule engine also applies this rule to the first round of every feature, whatever the rule chosen
    /// for the game (row 3).
    /// </summary>
    /// <param name="votes">The cards revealed in the round: at least one, all carrying a value
    /// ("?" and coffee cards are handled by the rule engine before).</param>
    /// <returns>
    /// <see cref="VoteOutcome.Validated"/> with the common card when all the votes are equal
    /// (row 1: 5, 5, 5 gives 5); <see cref="VoteOutcome.Revote"/> otherwise (row 2: 5, 5, 8).
    /// </returns>
    public VoteResult Evaluate(IReadOnlyList<Card> votes)
    {
        Card first = votes[0];
        return votes.All(card => card == first)
            ? new VoteResult(VoteOutcome.Validated, first)
            : new VoteResult(VoteOutcome.Revote);
    }
}
