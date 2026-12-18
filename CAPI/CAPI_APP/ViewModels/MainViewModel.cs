using CAPI_CORE;
using CommunityToolkit.Mvvm.ComponentModel;

namespace CAPI_APP.ViewModels;

/// <summary>
/// Drives the navigation between the screens of the application.
/// </summary>
/// <remarks>
/// Author: Corentin Legrand
/// </remarks>
public partial class MainViewModel : ObservableObject
{
    private IReadOnlyList<Feature> lastBacklog = Array.Empty<Feature>();

    /// <summary>
    /// Gets the view model of the screen currently displayed.
    /// </summary>
    [ObservableProperty]
    public partial ObservableObject CurrentViewModel { get; private set; }

    /// <summary>
    /// Initializes a new <see cref="MainViewModel"/> showing the setup screen, with no backlog loaded yet.
    /// </summary>
    /// <remarks>
    /// Modified by: Valentin Perroux (the backlog is loaded from a JSON file, US-03)
    /// </remarks>
    public MainViewModel()
    {
        CurrentViewModel = CreateSetup();
    }

    // Back on the setup screen, the backlog of the last game stays loaded so it does not have to be chosen again.
    private SetupViewModel CreateSetup()
    {
        SetupViewModel setup = new(lastBacklog);
        setup.GameStarted += (_, session) => StartGame(session);
        return setup;
    }

    private void StartGame(GameSession session)
    {
        lastBacklog = session.Features;
        ShowVoting(session);
    }

    private void ShowVoting(GameSession session)
    {
        VotingViewModel voting = new(session);
        voting.VoteRevealed += (_, _) => ShowReveal(session);
        voting.ReturnToSetupRequested += (_, _) => CurrentViewModel = CreateSetup();
        CurrentViewModel = voting;
    }

    private void ShowReveal(GameSession session)
    {
        RevealViewModel reveal = new(session);
        reveal.NextRoundRequested += (_, _) => ShowVoting(session);
        reveal.ReturnToSetupRequested += (_, _) => CurrentViewModel = CreateSetup();
        CurrentViewModel = reveal;
    }
}
