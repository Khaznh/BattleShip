using DG.Tweening;
using System.ComponentModel;
using UnityEngine;
using UnityEngine.EventSystems;

public class ButtonMoveHover : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [SerializeField] private Vector3 originalPosition;
    [SerializeField] private Vector3 goatPosition;

    [SerializeField] private float speed = 1f;

    public PlayerName belongTo;

    private RectTransform rectTransform;

    private void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (belongTo != GameManager.Instance.playerCurrentName)
        {
            return;
        }

        rectTransform.DOAnchorPos(goatPosition, speed);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if (belongTo != GameManager.Instance.playerCurrentName)
        {
            return;
        }

        rectTransform.DOAnchorPos(originalPosition, speed);
    }
}
