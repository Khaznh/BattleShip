using TMPro;
using UnityEngine;

public class GameOverPanel : MonoBehaviour
{
    public PlayerName belongTo;

    [SerializeField] private TextMeshProUGUI wintitle;
    [SerializeField] private TextMeshProUGUI shotText;
    [SerializeField] private TextMeshProUGUI hitText;
    [SerializeField] private TextMeshProUGUI missText;
    [SerializeField] private TextMeshProUGUI accuratyText;

    public void UpdateInfo(PlayerName winner)
    {
        if (winner == belongTo)
        {
            wintitle.text = "You Win";
        }
        else
        {
            wintitle.text = "You Lose";
            UpdateAlpha();
        }

        if (belongTo == PlayerName.A)
        {
            shotText.text = (GameManager.Instance.missA + GameManager.Instance.hitA).ToString();
            hitText.text = GameManager.Instance.hitA.ToString();
            missText.text = GameManager.Instance.missA.ToString();

            if (GameManager.Instance.hitA == 0 && GameManager.Instance.missA == 0)
            {
                accuratyText.text = "0%";
            }
            else
            {
                accuratyText.text = ((GameManager.Instance.hitA / (GameManager.Instance.missA + GameManager.Instance.hitA)) * 100).ToString() + "%";
            }
        }
        else
        {
            shotText.text = (GameManager.Instance.missB + GameManager.Instance.hitB).ToString();
            hitText.text = GameManager.Instance.hitB.ToString();
            missText.text = GameManager.Instance.missB.ToString();

            if (GameManager.Instance.hitB == 0 && GameManager.Instance.missB == 0)
            {
                accuratyText.text = "0%";
            }
            else
            {
                accuratyText.text = ((GameManager.Instance.hitB / (GameManager.Instance.missB + GameManager.Instance.hitB)) * 100).ToString() + "%";
            }
        }


    }

    private void UpdateAlpha()
    {
        transform.GetComponent<CanvasGroup>().alpha = 0.5f;
    }
}
