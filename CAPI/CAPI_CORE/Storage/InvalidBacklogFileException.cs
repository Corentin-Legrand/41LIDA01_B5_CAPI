namespace CAPI_CORE.Storage;

/// <summary>
/// The exception thrown when a backlog file cannot be read or does not describe a valid backlog.
/// </summary>
/// <remarks>
/// Author: Valentin Perroux
/// </remarks>
public class InvalidBacklogFileException : Exception
{
    /// <summary>
    /// Initializes a new <see cref="InvalidBacklogFileException"/> with a message explaining why the file is refused.
    /// </summary>
    /// <param name="message">The reason why the backlog file is refused.</param>
    /// <param name="innerException">The exception that caused the refusal, if any.</param>
    public InvalidBacklogFileException(string message, Exception? innerException = null)
        : base(message, innerException)
    {
    }
}
