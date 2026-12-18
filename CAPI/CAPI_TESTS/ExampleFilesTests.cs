using CAPI_CORE;
using CAPI_CORE.Storage;
using Xunit;

namespace CAPI_TESTS;

/// <summary>
/// Checks that the example files given in exemples/ can still be read by the application.
/// </summary>
/// <remarks>
/// Author: Valentin Perroux
/// </remarks>
public class ExampleFilesTests
{
    private static readonly string examplesFolder = Path.Combine(AppContext.BaseDirectory, "exemples");

    [Fact]
    public void ExampleBacklog_LoadsItsFiveFeatures()
    {
        // Act
        IReadOnlyList<Feature> features = BacklogStorage.LoadBacklog(Path.Combine(examplesFolder, "backlog.json"));

        // Assert
        Assert.Equal(5, features.Count);
    }

    [Fact]
    public void ExampleSave_ResumesOnThirdFeature()
    {
        // Act
        GameSession session = GameStorage.LoadGame(Path.Combine(examplesFolder, "sauvegarde-cafe.json"));

        // Assert
        Assert.Equal("F-03", session.CurrentFeature.Id);
    }
}
