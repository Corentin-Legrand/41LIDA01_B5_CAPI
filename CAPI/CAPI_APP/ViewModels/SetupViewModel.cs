using System.Collections.ObjectModel;
using CAPI_APP.Services;
using CAPI_CORE;
using CAPI_CORE.Rules;
using CAPI_CORE.Storage;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace CAPI_APP.ViewModels;

/// <summary>
/// Collects the players, the validation rule, the backlog and the optional discussion time limit of a new game
/// and starts it once the configuration is validated. main
/// </summary>
/// <remarks>
/// Author: Corentin Legrand
/// </remarks>
public partial class SetupViewModel : ObservableObject
{
    private const int MinimumPlayerCount = 2;
    private static readonly TimeSpan DefaultDiscussionDuration = TimeSpan.FromMinutes(2);

    private readonly ObservableCollection<Player> players = new();
    private IReadOnlyList<Feature> features;

    /// <summary>
    /// Gets or sets the nickname being typed for the next player to add.
    /// </summary>
    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(AddPlayerCommand))]
    [NotifyPropertyChangedFor(nameof(IsNewPlayerNameTaken))]
    public partial string NewPlayerName { get; set; }

    /// <summary>
    /// Gets a value indicating whether the nickname being typed is already used by a player of the game.
    /// </summary>
    public bool IsNewPlayerNameTaken
    {
        get { return players.Contains(new Player(NewPlayerName.Trim())); }
    }

    /// <summary>
    /// Gets the players added to the game so far.
    /// </summary>
    public ObservableCollection<Player> Players
    {
        get { return players; }
    }

    /// <summary>
    /// Gets or sets a value indicating whether the median rule is chosen instead of the strict rule.
    /// </summary>
    [ObservableProperty]
    public partial bool IsMedianRuleSelected { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether a timer limits the discussion time between the reveal of the votes and the next round.
    /// </summary>
    [ObservableProperty]
    public partial bool IsDiscussionTimerEnabled { get; set; }

    /// <summary>
    /// Gets the durations the animator can choose from to limit the discussion time.
    /// </summary>
    public IReadOnlyList<TimeSpan> DiscussionDurations { get; } = new List<TimeSpan>
    {
        TimeSpan.FromSeconds(30),
        TimeSpan.FromMinutes(1),
        TimeSpan.FromMinutes(2),
        TimeSpan.FromMinutes(3),
        TimeSpan.FromMinutes(5)
    };

    /// <summary>
    /// Gets or sets the discussion time limit applied when the discussion timer is enabled.
    /// </summary>
    [ObservableProperty]
    public partial TimeSpan SelectedDiscussionDuration { get; set; }

    /// <summary>
    /// Gets the features of the loaded backlog, in the order they will be voted on.
    /// </summary>
    public IReadOnlyList<Feature> Features
    {
        get { return features; }
    }

    /// <summary>
    /// Gets a short sentence telling whether a backlog is loaded and how many features it holds.
    /// </summary>
    /// <remarks>
    /// Author: Valentin Perroux
    /// </remarks>
    public string BacklogStatus
    {
        get
        {
            return features.Count == 0
                ? "Aucun backlog chargé. Exemple fourni : exemples/backlog.json."
                : $"{features.Count} fonctionnalité(s) à estimer, dans l'ordre du vote.";
        }
    }

    /// <summary>
    /// Occurs when the animator validates the configuration and starts the game.
    /// </summary>
    public event EventHandler<GameSession>? GameStarted;

    /// <summary>
    /// Initializes a new <see cref="SetupViewModel"/> with an empty list of players and the given backlog.
    /// </summary>
    /// <param name="features">The features of the backlog loaded before, or an empty list when none is loaded yet.</param>
    public SetupViewModel(IReadOnlyList<Feature> features)
    {
        this.features = features;
        NewPlayerName = string.Empty;
        SelectedDiscussionDuration = DefaultDiscussionDuration;
        players.CollectionChanged += (_, _) => StartGameCommand.NotifyCanExecuteChanged();
    }

    [RelayCommand(CanExecute = nameof(CanAddPlayer))]
    private void AddPlayer()
    {
        players.Add(new Player(NewPlayerName.Trim()));
        NewPlayerName = string.Empty;
    }

    private bool CanAddPlayer()
    {
        return !string.IsNullOrWhiteSpace(NewPlayerName) && !IsNewPlayerNameTaken;
    }

    [RelayCommand(CanExecute = nameof(CanStartGame))]
    private void StartGame()
    {
        IValidationRule rule = IsMedianRuleSelected ? new MedianRule() : new StrictRule();
        TimeSpan? discussionDuration = IsDiscussionTimerEnabled ? SelectedDiscussionDuration : null;
        GameStarted?.Invoke(this, new GameSession(players, features, rule, discussionDuration));
    }

    /// <remarks>
    /// Modified by: Valentin Perroux (a backlog must be loaded, US-03)
    /// </remarks>
    private bool CanStartGame()
    {
        return players.Count >= MinimumPlayerCount && features.Count > 0;
    }

    /// <remarks>
    /// Author: Valentin Perroux
    /// </remarks>
    [RelayCommand]
    private void LoadBacklog()
    {
        try
        {
            string path = DialogService.AskPathToOpen("Charger un backlog");
            features = BacklogStorage.LoadBacklog(path);
            OnPropertyChanged(nameof(Features));
            OnPropertyChanged(nameof(BacklogStatus));
            StartGameCommand.NotifyCanExecuteChanged();
        }
        catch (OperationCanceledException)
        {
            // The user closed the dialog without choosing a file: the loaded backlog does not change.
        }
        catch (InvalidBacklogFileException exception)
        {
            // The players and the rule already chosen are kept, so the animator can load another file.
            DialogService.ShowError($"Ce backlog ne peut pas être chargé : {exception.Message}.");
        }
    }

    /// <remarks>
    /// Author: Valentin Perroux
    /// </remarks>
    [RelayCommand]
    private void ResumeGame()
    {
        try
        {
            string path = DialogService.AskPathToOpen("Reprendre une partie sauvegardée");
            GameSession session = GameStorage.LoadGame(path);
            GameStarted?.Invoke(this, session);
        }
        catch (OperationCanceledException)
        {
            // The user closed the dialog without choosing a file: the setup screen stays displayed.
        }
        catch (InvalidSaveFileException exception)
        {
            DialogService.ShowError($"Cette sauvegarde ne peut pas être reprise : {exception.Message}");
        }
    }
}
