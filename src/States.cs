using Stateless;

public enum GameState
{
    PreTutorial,
    Tutorial,
    Playing,
    UpgradeMenu,
    StatsDisplay,
    GameOver
}

public enum GameTrigger
{
    AcceptTutorial,
    SkipTutorial,
    StartGame,
    OpenUpgradeMenu,
    CloseUpgradeMenu,
    OpenStats,
    CloseStats,
    PlayerDied,
    Restart
}

public class GameStateMachine
{
    private readonly StateMachine<GameState, GameTrigger> _machine;

    public GameState State    => _machine.State;
    public bool      IsInMenu => State == GameState.UpgradeMenu || State == GameState.StatsDisplay;

    public GameStateMachine()
    {
        _machine = new StateMachine<GameState, GameTrigger>(GameState.PreTutorial);

        _machine.Configure(GameState.PreTutorial)
            .Permit(GameTrigger.AcceptTutorial, GameState.Tutorial)
            .Permit(GameTrigger.SkipTutorial,   GameState.Playing);

        _machine.Configure(GameState.Tutorial)
            .Permit(GameTrigger.StartGame, GameState.Playing);

        _machine.Configure(GameState.Playing)
            .Permit(GameTrigger.OpenUpgradeMenu, GameState.UpgradeMenu)
            .Permit(GameTrigger.OpenStats,       GameState.StatsDisplay)
            .Permit(GameTrigger.PlayerDied,      GameState.GameOver);

        _machine.Configure(GameState.UpgradeMenu)
            .Permit(GameTrigger.CloseUpgradeMenu, GameState.Playing);

        _machine.Configure(GameState.StatsDisplay)
            .Permit(GameTrigger.CloseStats, GameState.Playing);

        _machine.Configure(GameState.GameOver)
            .Permit(GameTrigger.Restart, GameState.Playing);
    }

    public void Fire(GameTrigger trigger) => _machine.Fire(trigger);
}
