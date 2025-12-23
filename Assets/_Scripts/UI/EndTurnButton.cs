using UnityEngine;
using UnityEngine.UI;

public class EndTurnButton : MonoBehaviour
{
    private Button button;

    private void Start()
    {
        button = GetComponent<Button>();
        button.onClick.AddListener(OnEndTurnButtonClicked);
    }

    private void OnEndTurnButtonClicked()
    {
        GameManager.Instance.EndTurn();
    }
}
