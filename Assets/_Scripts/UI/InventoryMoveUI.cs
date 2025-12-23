using DG.Tweening;
using UnityEngine;

public class InventoryMoveUI : MonoBehaviour
{
    [SerializeField] private Vector3 originalPosition;
    [SerializeField] private Vector3 goatPosition;

    [SerializeField] private float speed = 1f;

    private RectTransform rectTransform;

    private void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
    }

    public void MoveToGoatPosition()
    {
        rectTransform.DOAnchorPos(goatPosition, speed);
    }

    public void MoveToOriginalPosition()
    {
        rectTransform.DOAnchorPos(originalPosition, speed);
    }
}
