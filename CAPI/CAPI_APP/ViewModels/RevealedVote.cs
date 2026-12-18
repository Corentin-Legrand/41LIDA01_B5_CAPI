using CAPI_CORE;

namespace CAPI_APP.ViewModels;

/// <summary>
/// Represents the card played by a player, as shown on the reveal screen.
/// </summary>
/// <remarks>
/// Author: Corentin Legrand
/// </remarks>
public readonly struct RevealedVote
{
    /// <summary>
    /// Gets the player who played the card.
    /// </summary>
    public Player Player { get; init; }

    /// <summary>
    /// Gets the card played.
    /// </summary>
    public Card Card { get; init; }

    /// <summary>
    /// Gets the position of the card among the values played in the round.
    /// </summary>
    public VoteExtreme Extreme { get; init; }

    /// <summary>
    /// Initializes a new <see cref="RevealedVote"/>.
    /// </summary>
    /// <param name="player">The player who played the card.</param>
    /// <param name="card">The card played.</param>
    /// <param name="extreme">The position of the card among the values played in the round.</param>
    public RevealedVote(Player player, Card card, VoteExtreme extreme)
    {
        Player = player;
        Card = card;
        Extreme = extreme;
    }
}
