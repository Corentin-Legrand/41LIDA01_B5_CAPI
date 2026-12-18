namespace CAPI_CORE;

/// <summary>
/// Counts down the time left to the players to discuss the revealed votes before the next round,
/// and signals once that this time is up.
/// </summary>
/// <remarks>
/// Author: Corentin Legrand
/// </remarks>
public class DiscussionTimer
{
    /// <summary>
    /// Gets the time left before the end of the discussion.
    /// </summary>
    public TimeSpan RemainingTime { get; private set; }

    /// <summary>
    /// Occurs once, when the remaining time reaches zero.
    /// </summary>
    public event EventHandler? Elapsed;

    /// <summary>
    /// Initializes a new <see cref="DiscussionTimer"/> leaving the given time to the discussion.
    /// </summary>
    /// <param name="duration">The time allowed for the discussion.</param>
    /// <exception cref="ArgumentOutOfRangeException">
    /// Thrown when the duration is zero or negative.
    /// </exception>
    public DiscussionTimer(TimeSpan duration)
    {
        ArgumentOutOfRangeException.ThrowIfLessThanOrEqual(duration, TimeSpan.Zero);
        RemainingTime = duration;
    }

    private bool IsElapsed
    {
        get { return RemainingTime == TimeSpan.Zero; }
    }

    /// <summary>
    /// Takes the given elapsed time off the remaining time, without going below zero,
    /// and raises <see cref="Elapsed"/> when the remaining time reaches zero.
    /// Does nothing once the time is up.
    /// </summary>
    /// <param name="elapsedTime">The time elapsed since the previous count down.</param>
    /// <exception cref="ArgumentOutOfRangeException">
    /// Thrown when the elapsed time is negative.
    /// </exception>
    public void CountDown(TimeSpan elapsedTime)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(elapsedTime, TimeSpan.Zero);

        if (!IsElapsed)
        {
            RemainingTime = elapsedTime < RemainingTime ? RemainingTime - elapsedTime : TimeSpan.Zero;

            if (IsElapsed)
            {
                Elapsed?.Invoke(this, EventArgs.Empty);
            }
        }
    }
}
