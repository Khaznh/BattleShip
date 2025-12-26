using UnityEngine;
using UnityEngine.UI;

public class EndTurnButton : MonoBehaviour
{
    private Button button;

    public PlayerName belongTo;

    private void Start()
    {
        button = GetComponent<Button>();
        button.onClick.AddListener(OnEndTurnButtonClicked);
    }

    private void OnEndTurnButtonClicked()
    {
        if (belongTo != GameManager.Instance.playerCurrentName)
        {
            return;
        }

        GameManager.Instance.EndTurn();
    }
}
