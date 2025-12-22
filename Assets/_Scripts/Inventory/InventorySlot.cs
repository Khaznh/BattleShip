using UnityEngine;
using UnityEngine.UI;

public class InventorySlot : MonoBehaviour
{
    [SerializeField] private GameObject imgToChange;

    private PowerUp powerUp;

    public void Init(PowerUp powerUp)
    {
        this.powerUp = powerUp;
        imgToChange.GetComponent<Image>().sprite = UIDatabase.Instance.GetSprite(powerUp.powerUpType);
        GetComponent<Button>().onClick.AddListener(OnClick);
    }

    public void OnClick()
    {
        GameManager.Instance.UsePowerUp(powerUp);
    }
}
