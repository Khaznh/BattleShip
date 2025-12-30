using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneChange : MonoBehaviour
{
    public void LoadGameScene()
    {
        SceneManager.LoadScene("GameScene");
    }

    public void Quit()
    {
        Application.Quit();
    }

    public void LoadStartScene()
    {
        SceneManager.LoadScene("StartMenu");
    }

    public void PlayerDou()
    {
        GameModeManager.Instance.currentGameMode = GameMode.Duo;
        SceneManager.LoadScene("GameScene");
    }

    public void PlayerSingle()
    {
        GameModeManager.Instance.currentGameMode = GameMode.Single;
        SceneManager.LoadScene("GameScene");
    }
}
