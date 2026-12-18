using CAPI_CORE;
using Xunit;

namespace CAPI_TESTS;

/// <summary>
/// Tests of the timer limiting the discussion between the reveal of the votes and the next round (US-12).
/// </summary>
/// <remarks>
/// Author: Corentin Legrand
/// </remarks>
public class DiscussionTimerTests
{
    private static readonly TimeSpan TwoMinutes = TimeSpan.FromMinutes(2);
    private static readonly TimeSpan OneSecond = TimeSpan.FromSeconds(1);

    [Fact]
    public void Constructor_PositiveDuration_RemainingTimeIsTheWholeDuration()
    {
        // Arrange
        DiscussionTimer timer = new(TwoMinutes);

        // Act
        TimeSpan remainingTime = timer.RemainingTime;

        // Assert
        Assert.Equal(TwoMinutes, remainingTime);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-30)]
    public void Constructor_ZeroOrNegativeDuration_Throws(int durationInSeconds)
    {
        // Why it matters: a timer with no time left would start the next round as soon as the votes are revealed.
        // Arrange
        TimeSpan duration = TimeSpan.FromSeconds(durationInSeconds);

        // Act
        Action createTimer = () => new DiscussionTimer(duration);

        // Assert
        Assert.Throws<ArgumentOutOfRangeException>(createTimer);
    }

    [Fact]
    public void CountDown_LessThanRemainingTime_DecreasesRemainingTime()
    {
        // Arrange
        DiscussionTimer timer = new(TwoMinutes);

        // Act
        timer.CountDown(OneSecond);

        // Assert
        Assert.Equal(TimeSpan.FromSeconds(119), timer.RemainingTime);
    }

    [Fact]
    public void CountDown_LessThanRemainingTime_DoesNotRaiseElapsed()
    {
        // Arrange
        DiscussionTimer timer = new(TwoMinutes);
        int elapsedCount = 0;
        timer.Elapsed += (_, _) => elapsedCount++;

        // Act
        timer.CountDown(TwoMinutes - OneSecond);

        // Assert
        Assert.Equal(0, elapsedCount);
    }

    [Fact]
    public void CountDown_ExactlyRemainingTime_RaisesElapsed()
    {
        // Arrange
        DiscussionTimer timer = new(TwoMinutes);
        int elapsedCount = 0;
        timer.Elapsed += (_, _) => elapsedCount++;

        // Act
        timer.CountDown(TwoMinutes);

        // Assert
        Assert.Equal(1, elapsedCount);
    }

    [Fact]
    public void CountDown_MoreThanRemainingTime_StopsAtZero()
    {
        // Why it matters: the remaining time is displayed on the reveal screen and must never be negative.
        // Arrange
        DiscussionTimer timer = new(OneSecond);

        // Act
        timer.CountDown(TwoMinutes);

        // Assert
        Assert.Equal(TimeSpan.Zero, timer.RemainingTime);
    }

    [Fact]
    public void CountDown_AfterTimeIsUp_DoesNotRaiseElapsedAgain()
    {
        // Why it matters: each Elapsed starts a new round, the next round must start only once.
        // Arrange
        DiscussionTimer timer = new(OneSecond);
        int elapsedCount = 0;
        timer.Elapsed += (_, _) => elapsedCount++;
        timer.CountDown(OneSecond);

        // Act
        timer.CountDown(OneSecond);

        // Assert
        Assert.Equal(1, elapsedCount);
    }

    [Fact]
    public void CountDown_NegativeElapsedTime_Throws()
    {
        // Why it matters: a negative elapsed time would give the players more discussion time than allowed.
        // Arrange
        DiscussionTimer timer = new(TwoMinutes);

        // Act
        Action countDown = () => timer.CountDown(-OneSecond);

        // Assert
        Assert.Throws<ArgumentOutOfRangeException>(countDown);
    }
}
