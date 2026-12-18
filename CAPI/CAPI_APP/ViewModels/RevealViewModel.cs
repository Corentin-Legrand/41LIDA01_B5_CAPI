using System.IO;
using System.Windows.Threading;
using CAPI_APP.Services;
using CAPI_CORE;
using CAPI_CORE.Rules;
using CAPI_CORE.Storage;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace CAPI_APP.ViewModels;

/// <summary>
/// Shows the card played by each player once the votes of the round are revealed,
/// and the decision taken by the rule engine for the round. When the discussion time is limited,
/// counts it down and starts the next round on its own once it is up.
/// </summary>
/// <remarks>
/// Author: Corentin Legrand
/// </remarks>
public partial class RevealViewModel : InGameViewModel
{
    private const string DefaultSaveFileName = "sauvegarde-capi.json";
    private const string DefaultExportFileName = "estimations-capi.json";
    private static readonly TimeSpan CountDownInterval = TimeSpan.FromSeconds(1);

    private readonly GameSession session;
    private readonly Feature feature;
    private readonly IReadOnlyDictionary<Player, Card> votes;
    private readonly VoteResult result;
    private readonly bool hasGameEnded;
    private readonly bool isCoffeeBreak;
    private readonly bool isBacklogEstimated;
    private readonly IReadOnlyDictionary<Feature, Card> estimates;
    private readonly bool isRevoteForQuestionMark;
    private readonly string questionMarkPlayerNames;
    private readonly bool isRevoteForCoffee;
    private readonly bool isRevoteForDisagreement;

    /// <summary>
    /// Gets the feature voted on during the revealed round.
    /// </summary>
    public Feature Feature
    {
        get { return feature; }
    }

    /// <summary>
    /// Gets the card played by each player during the revealed round.
    /// </summary>
    public IReadOnlyDictionary<Player, Card> Votes
    {
        get { return votes; }
    }

    /// <summary>
    /// Gets the card played by each player, with its position among the values played, as shown on the reveal screen.
    /// </summary>
    public IReadOnlyList<RevealedVote> RevealedVotes { get; }

    /// <summary>
    /// Gets the decision taken by the rule engine for the revealed round.
    /// </summary>
    public VoteResult Result
    {
        get { return result; }
    }

    /// <summary>
    /// Gets a value indicating whether the game is over, because the backlog is estimated or the players asked for a coffee break.
    /// </summary>
    public bool HasGameEnded
    {
        get { return hasGameEnded; }
    }

    /// <summary>
    /// Gets a value indicating whether every player played the coffee card, so the game can be saved.
    /// </summary>
    /// <remarks>
    /// Author: Valentin Perroux
    /// </remarks>
    public bool IsCoffeeBreak
    {
        get { return isCoffeeBreak; }
    }

    /// <summary>
    /// Gets a value indicating whether every feature of the backlog is estimated, so the estimates can be exported.
    /// </summary>
    /// <remarks>
    /// Author: Valentin Perroux
    /// </remarks>
    public bool IsBacklogEstimated
    {
        get { return isBacklogEstimated; }
    }

    /// <summary>
    /// Gets the card retained for each feature validated so far.
    /// </summary>
    public IReadOnlyDictionary<Feature, Card> Estimates
    {
        get { return estimates; }
    }

    /// <summary>
    /// Gets a value indicating whether the team revotes because at least one player played the "?" card.
    /// </summary>
    public bool IsRevoteForQuestionMark
    {
        get { return isRevoteForQuestionMark; }
    }

    /// <summary>
    /// Gets the names of the players who played the "?" card, separated by commas.
    /// </summary>
    public string QuestionMarkPlayerNames
    {
        get { return questionMarkPlayerNames; }
    }

    /// <summary>
    /// Gets a value indicating whether the team revotes because only some players played the coffee card.
    /// </summary>
    public bool IsRevoteForCoffee
    {
        get { return isRevoteForCoffee; }
    }

    /// <summary>
    /// Gets a value indicating whether the team revotes only because the rule did not allow to validate the votes.
    /// </summary>
    public bool IsRevoteForDisagreement
    {
        get { return isRevoteForDisagreement; }
    }

    /// <summary>
    /// Gets a value indicating whether a timer limits the discussion before the next round starts on its own.
    /// </summary>
    public bool HasDiscussionTimer { get; }

    /// <summary>
    /// Gets the discussion time left before the next round starts on its own.
    /// </summary>
    [ObservableProperty]
    public partial TimeSpan RemainingDiscussionTime { get; private set; }

    /// <summary>
    /// Occurs when the players move on to the next round.
    /// </summary>
    public event EventHandler? NextRoundRequested;

    /// <summary>
    /// Initializes a new <see cref="RevealViewModel"/> revealing and concluding the current round of the given game.
    /// </summary>
    /// <param name="session">The game whose current round has been voted by every player.</param>
    public RevealViewModel(GameSession session)
    {
        this.session = session;
        feature = session.CurrentFeature;
        votes = session.RevealVote();
        RevealedVotes = GetRevealedVotes();
        result = session.ConcludeRound();
        isCoffeeBreak = result.Outcome == VoteOutcome.CoffeeBreak;
        isBacklogEstimated = session.IsBacklogEstimated;
        hasGameEnded = isCoffeeBreak || isBacklogEstimated;
        estimates = session.Estimates;

        bool isRevote = result.Outcome == VoteOutcome.Revote;
        questionMarkPlayerNames = string.Join(", ", GetPlayerNamesWhoPlayed(Card.QuestionMarkLabel));
        isRevoteForQuestionMark = isRevote && questionMarkPlayerNames.Length > 0;
        isRevoteForCoffee = isRevote && GetPlayerNamesWhoPlayed(Card.CoffeeLabel).Any();
        isRevoteForDisagreement = isRevote && !isRevoteForQuestionMark && !isRevoteForCoffee;

        if (session.DiscussionDuration is TimeSpan discussionDuration && !hasGameEnded)
        {
            HasDiscussionTimer = true;
            StartDiscussionTimer(discussionDuration);
        }
    }

    private IReadOnlyList<RevealedVote> GetRevealedVotes()
    {
        ExtremeVotes extremeVotes = new(votes.Values.ToList());
        return votes.Select(vote => new RevealedVote(vote.Key, vote.Value, extremeVotes.GetExtreme(vote.Value))).ToList();
    }

    private IEnumerable<string> GetPlayerNamesWhoPlayed(string label)
    {
        return votes.Where(vote => vote.Value.Label == label).Select(vote => vote.Key.Name);
    }

    private void StartDiscussionTimer(TimeSpan duration)
    {
        DiscussionTimer discussionTimer = new(duration);
        DispatcherTimer ticker = new() { Interval = CountDownInterval };

        ticker.Tick += (_, _) =>
        {
            discussionTimer.CountDown(ticker.Interval);
            RemainingDiscussionTime = discussionTimer.RemainingTime;
        };
        discussionTimer.Elapsed += (_, _) => StartNextRound();
        NextRoundRequested += (_, _) => ticker.Stop();
        ReturnToSetupRequested += (_, _) => ticker.Stop();

        RemainingDiscussionTime = discussionTimer.RemainingTime;
        ticker.Start();
    }

    [RelayCommand]
    private void StartNextRound()
    {
        NextRoundRequested?.Invoke(this, EventArgs.Empty);
    }

    /// <remarks>
    /// Author: Valentin Perroux
    /// </remarks>
    [RelayCommand]
    private void SaveGame()
    {
        try
        {
            string path = DialogService.AskPathToSave("Sauvegarder la partie", DefaultSaveFileName);
            GameStorage.SaveGame(session, path);
            DialogService.ShowInformation($"Partie sauvegardée dans {path}. Vous pourrez la reprendre depuis le menu.");
            RequestReturnToSetup();
        }
        catch (OperationCanceledException)
        {
            // The user closed the dialog without choosing a file: the reveal screen stays displayed.
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
        {
            DialogService.ShowError($"La partie n'a pas pu être sauvegardée : {exception.Message}");
        }
    }

    /// <remarks>
    /// Author: Valentin Perroux
    /// </remarks>
    [RelayCommand]
    private void ExportEstimates()
    {
        try
        {
            string path = DialogService.AskPathToSave("Exporter les estimations", DefaultExportFileName);
            GameStorage.ExportEstimates(session, path);
            DialogService.ShowInformation($"Estimations exportées dans {path}.");
        }
        catch (OperationCanceledException)
        {
            // The user closed the dialog without choosing a file: the reveal screen stays displayed.
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
        {
            DialogService.ShowError($"Les estimations n'ont pas pu être exportées : {exception.Message}");
        }
    }
}
