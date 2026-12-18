using CAPI_CORE;
using CAPI_CORE.Storage;
using Xunit;

namespace CAPI_TESTS;

/// <summary>
/// Tests of the loading of a backlog JSON file (US-03) and of the messages given for an invalid file (US-04).
/// </summary>
/// <remarks>
/// Author: Valentin Perroux
/// </remarks>
public class BacklogStorageTests
{
    [Fact]
    public void CA_03_1_ValidBacklog_FeaturesLoadedInOrder()
    {
        // Arrange
        string json = """
            {
              "projet": "Bibliothèque en ligne",
              "fonctionnalites": [
                { "id": "F1", "titre": "Rechercher un livre par titre" },
                { "id": "F2", "titre": "Emprunter un livre disponible" },
                { "id": "F3", "titre": "Recevoir un rappel avant la date de retour" }
              ]
            }
            """;

        // Act
        IReadOnlyList<Feature> features = BacklogStorage.DeserializeBacklog(json);

        // Assert
        Assert.Equal(new[] { "F1", "F2", "F3" }, features.Select(feature => feature.Id));
    }

    [Fact]
    public void CA_03_2_EmptyFeatureList_RefusedAsEmptyBacklog()
    {
        // Arrange
        string json = """{ "projet": "Vide", "fonctionnalites": [] }""";

        // Act
        InvalidBacklogFileException exception =
            Assert.Throws<InvalidBacklogFileException>(() => BacklogStorage.DeserializeBacklog(json));

        // Assert
        Assert.Contains("backlog vide", exception.Message);
    }

    [Fact]
    public void CA_03_3_DuplicateId_RefusedWithTheId()
    {
        // Why it matters: estimates and saves find a feature by its id, so two F1 would mix their difficulties.
        // Arrange
        string json = """{ "fonctionnalites": [ { "id": "F1", "titre": "A" }, { "id": "F1", "titre": "B" } ] }""";

        // Act
        InvalidBacklogFileException exception =
            Assert.Throws<InvalidBacklogFileException>(() => BacklogStorage.DeserializeBacklog(json));

        // Assert
        Assert.Contains("identifiant en double : F1", exception.Message);
    }

    [Fact]
    public void CA_03_4_MissingTitle_RefusedWithTheFeatureId()
    {
        // Arrange
        string json = """{ "fonctionnalites": [ { "id": "F1" }, { "id": "F2", "titre": "B" } ] }""";

        // Act
        InvalidBacklogFileException exception =
            Assert.Throws<InvalidBacklogFileException>(() => BacklogStorage.DeserializeBacklog(json));

        // Assert
        Assert.Contains("F1 : titre manquant", exception.Message);
    }

    [Fact]
    public void CA_04_1_MissingFile_RefusedWithThePath()
    {
        // Arrange
        string path = Path.Combine(Path.GetTempPath(), "capi-backlog-qui-n-existe-pas.json");

        // Act
        InvalidBacklogFileException exception =
            Assert.Throws<InvalidBacklogFileException>(() => BacklogStorage.LoadBacklog(path));

        // Assert
        Assert.Contains($"fichier introuvable : {path}", exception.Message);
    }

    [Fact]
    public void CA_04_2_MalformedJson_RefusedWithTheLine()
    {
        // Why it matters: the line number lets the animator fix the file in a text editor.
        // Arrange
        string json = "{\n  \"fonctionnalites\": [\n    { \"id\": \"F1\", \"titre\": \"A\" ,,\n  ]\n}";

        // Act
        InvalidBacklogFileException exception =
            Assert.Throws<InvalidBacklogFileException>(() => BacklogStorage.DeserializeBacklog(json));

        // Assert
        Assert.Contains("JSON invalide à la ligne 3", exception.Message);
    }
}
