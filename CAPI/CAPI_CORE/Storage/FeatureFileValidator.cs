using CAPI_CORE.Storage.Files;

namespace CAPI_CORE.Storage;

/// <summary>
/// Checks the features read from a JSON file (backlog or save) before they become <see cref="Feature"/> values.
/// </summary>
/// <remarks>
/// Author: Valentin Perroux
/// </remarks>
public static class FeatureFileValidator
{
    /// <summary>
    /// Finds why the features of a file cannot be estimated: no feature, a feature without identifier or title,
    /// or two features with the same identifier.
    /// </summary>
    /// <param name="files">The features read from the file.</param>
    /// <returns>The reason why the features are refused, or an empty string when they are valid.</returns>
    public static string FindProblem(List<FeatureFile>? files)
    {
        string problem = string.Empty;
        List<FeatureFile> features = files ?? new List<FeatureFile>();
        FeatureFile? featureWithoutTitle = features.FirstOrDefault(feature => string.IsNullOrWhiteSpace(feature.Title));
        string? duplicateId = features
            .GroupBy(feature => feature.Id, StringComparer.Ordinal)
            .FirstOrDefault(group => group.Count() > 1)?.Key;

        if (features.Count == 0)
        {
            problem = "backlog vide, le fichier ne contient aucune fonctionnalité";
        }
        else if (features.Any(feature => string.IsNullOrWhiteSpace(feature.Id)))
        {
            problem = "une fonctionnalité n'a pas d'identifiant";
        }
        else if (featureWithoutTitle is not null)
        {
            problem = $"{featureWithoutTitle.Id} : titre manquant";
        }
        else if (duplicateId is not null)
        {
            problem = $"identifiant en double : {duplicateId}";
        }

        return problem;
    }

    /// <summary>
    /// Converts features already checked by <see cref="FindProblem"/> into <see cref="Feature"/> values, in the same order.
    /// </summary>
    /// <param name="files">The features read from the file, without problem.</param>
    /// <returns>The features to estimate, in the order of the file.</returns>
    public static List<Feature> ToFeatures(List<FeatureFile> files)
    {
        return files.Select(feature => new Feature(feature.Id!, feature.Title!, feature.Description)).ToList();
    }
}
