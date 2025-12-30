using UnityEngine;

public class GameModeManager : Singleton<GameModeManager>
{
    public GameMode currentGameMode;

    public override void Awake()
    {
        base.Awake();

        DontDestroyOnLoad(this);
        currentGameMode = GameMode.Duo;
    }

    public void GameModeSingle()
    {
        currentGameMode = GameMode.Single;
    }

    public void GameModeDou()
    {
        currentGameMode = GameMode.Duo;
    }
}
