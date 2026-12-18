using System.Text.Json;
using CAPI_CORE.Storage.Files;

namespace CAPI_CORE.Storage;

/// <summary>
/// Reads the backlog to estimate from a JSON file (US-03) and explains why a file is refused (US-04).
/// </summary>
/// <remarks>
/// Author: Valentin Perroux
/// </remarks>
public static class BacklogStorage
{
    private static readonly JsonSerializerOptions jsonOptions = new()
    {
        AllowTrailingCommas = true,
        ReadCommentHandling = JsonCommentHandling.Skip
    };

    /// <summary>
    /// Reads the features of a backlog from the content of a JSON file.
    /// </summary>
    /// <param name="json">The content of the backlog file.</param>
    /// <returns>The features to estimate, in the order of the file.</returns>
    /// <exception cref="InvalidBacklogFileException">
    /// Thrown when the content is not valid JSON (the message gives the line) or when the backlog is empty,
    /// has a feature without identifier or title, or two features with the same identifier.
    /// </exception>
    public static IReadOnlyList<Feature> DeserializeBacklog(string json)
    {
        BacklogFile file = ParseBacklogFile(json);
        string problem = FeatureFileValidator.FindProblem(file.Features);
        if (problem.Length > 0)
        {
            throw new InvalidBacklogFileException(problem);
        }

        return FeatureFileValidator.ToFeatures(file.Features!);
    }

    /// <summary>
    /// Reads the features of a backlog from a JSON file.
    /// </summary>
    /// <param name="path">The path of the backlog file.</param>
    /// <returns>The features to estimate, in the order of the file.</returns>
    /// <exception cref="InvalidBacklogFileException">
    /// Thrown when the file does not exist or cannot be read, or when its content is not a valid backlog.
    /// </exception>
    public static IReadOnlyList<Feature> LoadBacklog(string path)
    {
        if (!File.Exists(path))
        {
            throw new InvalidBacklogFileException($"fichier introuvable : {path}");
        }

        string json = string.Empty;
        try
        {
            json = File.ReadAllText(path);
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
        {
            throw new InvalidBacklogFileException($"le fichier ne peut pas être lu : {path}", exception);
        }

        return DeserializeBacklog(json);
    }

    private static BacklogFile ParseBacklogFile(string json)
    {
        BacklogFile? file = null;
        try
        {
            file = JsonSerializer.Deserialize<BacklogFile>(json, jsonOptions);
        }
        catch (JsonException exception)
        {
            // System.Text.Json counts lines from 0: the user expects the line shown by a text editor.
            string line = exception.LineNumber is long lineNumber ? $" à la ligne {lineNumber + 1}" : string.Empty;
            throw new InvalidBacklogFileException($"JSON invalide{line}", exception);
        }

        return file ?? throw new InvalidBacklogFileException("backlog vide, le fichier ne contient aucune fonctionnalité");
    }
}
