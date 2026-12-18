using CAPI_CORE;
using Xunit;

namespace CAPI_TESTS;

/// <summary>
/// Tests of the designation of the cards carrying the lowest and the highest values of a round (US-13).
/// </summary>
/// <remarks>
/// Author: Corentin Legrand
/// </remarks>
public class ExtremeVotesTests
{
    private static readonly Card Three = new("3", 3);
    private static readonly Card Five = new("5", 5);
    private static readonly Card Eight = new("8", 8);
    private static readonly Card QuestionMark = new(Card.QuestionMarkLabel);
    private static readonly Card Coffee = new(Card.CoffeeLabel);

    [Fact]
    public void GetExtreme_DifferentValues_LowestCardIsLowest()
    {
        // Arrange
        ExtremeVotes extremeVotes = new(new[] { Three, Five, Eight });

        // Act
        VoteExtreme extreme = extremeVotes.GetExtreme(Three);

        // Assert
        Assert.Equal(VoteExtreme.Lowest, extreme);
    }

    [Fact]
    public void GetExtreme_DifferentValues_HighestCardIsHighest()
    {
        // Arrange
        ExtremeVotes extremeVotes = new(new[] { Three, Five, Eight });

        // Act
        VoteExtreme extreme = extremeVotes.GetExtreme(Eight);

        // Assert
        Assert.Equal(VoteExtreme.Highest, extreme);
    }

    [Fact]
    public void GetExtreme_DifferentValues_MiddleCardIsNotAnExtreme()
    {
        // Arrange
        ExtremeVotes extremeVotes = new(new[] { Three, Five, Eight });

        // Act
        VoteExtreme extreme = extremeVotes.GetExtreme(Five);

        // Assert
        Assert.Equal(VoteExtreme.None, extreme);
    }

    [Fact]
    public void GetExtreme_LowestValuePlayedTwice_SharedCardIsLowest()
    {
        // Why it matters: every player who played the lowest value is designated, not only the first one.
        // Arrange
        ExtremeVotes extremeVotes = new(new[] { Three, Three, Eight });

        // Act
        VoteExtreme extreme = extremeVotes.GetExtreme(Three);

        // Assert
        Assert.Equal(VoteExtreme.Lowest, extreme);
    }

    [Fact]
    public void GetExtreme_UnanimousVotes_CardIsNotAnExtreme()
    {
        // Why it matters: when everyone agrees, the lowest and the highest values are the same and nobody is designated.
        // Arrange
        ExtremeVotes extremeVotes = new(new[] { Five, Five, Five });

        // Act
        VoteExtreme extreme = extremeVotes.GetExtreme(Five);

        // Assert
        Assert.Equal(VoteExtreme.None, extreme);
    }

    [Fact]
    public void GetExtreme_QuestionMarkAmongValues_QuestionMarkIsNotAnExtreme()
    {
        // Arrange
        ExtremeVotes extremeVotes = new(new[] { QuestionMark, Five, Eight });

        // Act
        VoteExtreme extreme = extremeVotes.GetExtreme(QuestionMark);

        // Assert
        Assert.Equal(VoteExtreme.None, extreme);
    }

    [Fact]
    public void GetExtreme_CardsWithoutValueAmongValues_LowestValueIsStillLowest()
    {
        // Why it matters: "?" and coffee cards carry no value and must not hide the lowest value actually played.
        // Arrange
        ExtremeVotes extremeVotes = new(new[] { QuestionMark, Coffee, Five, Eight });

        // Act
        VoteExtreme extreme = extremeVotes.GetExtreme(Five);

        // Assert
        Assert.Equal(VoteExtreme.Lowest, extreme);
    }

    [Fact]
    public void GetExtreme_SingleValueAmongCardsWithoutValue_CardIsNotAnExtreme()
    {
        // Arrange
        ExtremeVotes extremeVotes = new(new[] { Five, QuestionMark, Coffee });

        // Act
        VoteExtreme extreme = extremeVotes.GetExtreme(Five);

        // Assert
        Assert.Equal(VoteExtreme.None, extreme);
    }

    [Fact]
    public void GetExtreme_NoVotes_CardIsNotAnExtreme()
    {
        // Arrange
        ExtremeVotes extremeVotes = new(Array.Empty<Card>());

        // Act
        VoteExtreme extreme = extremeVotes.GetExtreme(Five);

        // Assert
        Assert.Equal(VoteExtreme.None, extreme);
    }
}
