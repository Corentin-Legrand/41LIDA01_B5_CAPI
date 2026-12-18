namespace CAPI_CORE.Rules;

/// <summary>
/// Decides the outcome of a round from the revealed votes, the round number and the rule chosen for the game.
/// It applies what is common to every rule (first round played unanimously, "?" card, coffee card)
/// and delegates the rest to the chosen <see cref="IValidationRule"/>.
/// The row numbers quoted in this documentation refer to our decision table (deliverable R2, docs/rendus/R2_B05.pdf).
/// </summary>
/// <remarks>
/// Author: Valentin Perroux
/// </remarks>
public class RuleEngine
{
    private readonly IValidationRule rule;
    private readonly IValidationRule firstRoundRule = new StrictRule();

    /// <summary>
    /// Initializes a new <see cref="RuleEngine"/> applying the given rule from the second round onwards.
    /// </summary>
    /// <param name="rule">The rule chosen for the game.</param>
    public RuleEngine(IValidationRule rule)
    {
        this.rule = rule;
    }

    /// <summary>
    /// Evaluates the revealed votes of a round and decides whether the feature is validated, revoted or paused.
    /// It applies the decisions of the decision table that are common to every rule:
    /// <list type="bullet">
    /// <item><description>row 3: in the first round, every rule requires unanimity, so the strict rule is applied whatever the rule chosen for the game (8, 8, 5 in the first round with the median rule gives a revote);</description></item>
    /// <item><description>row 4: when every player played the coffee card, the game is paused (coffee break), whatever the round and the rule;</description></item>
    /// <item><description>rows 6 and 8, decisions D-01 and D-02: a "?" card, or a coffee card played by only some players, carries no value, so the players revote;</description></item>
    /// <item><description>decision D-04: when no vote was received, the players revote.</description></item>
    /// </list>
    /// From the second round onwards, the votes are then evaluated by the rule chosen for the game.
    /// </summary>
    /// <param name="votes">The cards revealed in the round, one per player.</param>
    /// <param name="roundNumber">The number of the round on the current feature, starting at 1.</param>
    /// <returns>
    /// <see cref="VoteOutcome.CoffeeBreak"/> when every player played the coffee card;
    /// <see cref="VoteOutcome.Validated"/> with the retained card when the applied rule validates the votes;
    /// <see cref="VoteOutcome.Revote"/> otherwise.
    /// </returns>
    public VoteResult Evaluate(IReadOnlyList<Card> votes, int roundNumber)
    {
        // The players revote by default: when nobody voted, or when "?" or a coffee card played by only
        // some players carries no value, no estimate can be computed.
        VoteResult result = new(VoteOutcome.Revote);
        // Checked before All(): All() is true on an empty list, which would otherwise trigger a coffee break.
        bool hasVotes = votes.Count > 0;

        if (hasVotes && votes.All(card => card.Label == Card.CoffeeLabel))
        {
            result = new VoteResult(VoteOutcome.CoffeeBreak);
        }
        else if (hasVotes && votes.All(card => card.Value is not null))
        {
            result = roundNumber == 1 ? firstRoundRule.Evaluate(votes) : rule.Evaluate(votes);
        }

        return result;
    }
}
