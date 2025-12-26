using UnityEngine;
using UnityEngine.UI;

public class GiveUpButton : MonoBehaviour
{
    private Button button;
    public PlayerName belongTo;

    private void Start()
    {
        button = GetComponent<Button>();
        button.onClick.AddListener(GiveUp);
    }

    private void GiveUp()
    {
        if (belongTo != GameManager.Instance.playerCurrentName)
        {
            return;
        }

        GameManager.Instance.GiveUp();
    }
}
