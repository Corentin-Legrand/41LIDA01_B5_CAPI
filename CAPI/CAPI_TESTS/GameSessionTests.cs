using CAPI_CORE;
using CAPI_CORE.Rules;
using Xunit;

namespace CAPI_TESTS;

/// <summary>
/// Tests of the configuration kept by a game session.
/// </summary>
/// <remarks>
/// Author: Corentin Legrand
/// </remarks>
public class GameSessionTests
{
    private static readonly Player[] Players = { new("Alice"), new("Bob") };
    private static readonly Feature[] Features = { new("F-01", "Créer un compte") };

    [Fact]
    public void Constructor_WithoutDiscussionDuration_DoesNotLimitDiscussion()
    {
        // Why it matters: the discussion timer is optional, a game configured without it must not start rounds on its own.
        // Arrange
        GameSession session = new(Players, Features, new StrictRule());

        // Act
        TimeSpan? discussionDuration = session.DiscussionDuration;

        // Assert
        Assert.Null(discussionDuration);
    }

    [Fact]
    public void Constructor_WithDiscussionDuration_KeepsTheChosenDuration()
    {
        // Arrange
        TimeSpan chosenDuration = TimeSpan.FromMinutes(2);
        GameSession session = new(Players, Features, new StrictRule(), chosenDuration);

        // Act
        TimeSpan? discussionDuration = session.DiscussionDuration;

        // Assert
        Assert.Equal(chosenDuration, discussionDuration);
    }
}
