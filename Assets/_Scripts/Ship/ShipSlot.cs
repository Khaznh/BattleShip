using UnityEngine;
using UnityEngine.UI;

public class ShipSlot : MonoBehaviour
{
    [SerializeField] private Image spriteRenderer;
    [SerializeField] private Button button;
    [SerializeField] private Image select;

    private Ship ship;

    private void Awake()
    {
        spriteRenderer = transform.GetComponentInChildren<Image>();
        button = transform.GetComponentInChildren<Button>();
        //select = transform.GetComponent<Image>();
    }

    public void Init(Ship ship)
    {
        this.ship = ship;
        spriteRenderer.sprite = UIDatabase.Instance.GetSprite(ship);
        button.onClick.AddListener(OnButtonClick);
    }

    private void OnButtonClick()
    {
        GameManager.Instance.PlaceShip(ship);
    }
}
