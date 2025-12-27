using UnityEngine;

public class Cell : MonoBehaviour
{
    public int x;
    public int y;

    public GridManager gridManager;
    public SpriteRenderer spriteRenderer;
    public SpriteRenderer border;

    public bool isPreviewed = false;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        border = transform.GetChild(0).GetChild(0).GetComponent<SpriteRenderer>();
    }

    private void Start()
    {
        UpdateColor();
    }

    private void OnMouseDown()
    {
        GameManager.Instance.HandleCellClicked(gridManager, x, y);
    }

    private void OnMouseEnter()
    {
        GameManager.Instance.HandleCellPreview(gridManager, x, y);
    }

    private void OnMouseExit()
    {
        GameManager.Instance.HandleCellExitPreview(gridManager, x, y);
    }

    public void UpdateColor()
    {
        switch (gridManager.grid[x, y])
        {
            case CellStates.Empty:
                spriteRenderer.color = new Color(0.1f, 0.2f, 0.5f);
                break;
            case CellStates.Ship:
                if (GameManager.Instance.fsm.currentState == GameManager.Instance.placeShipAState || GameManager.Instance.fsm.currentState == GameManager.Instance.placeShipBState || isPreviewed)
                {
                    ClearColor();
                } else
                {
                    spriteRenderer.color = new Color(0.1f, 0.2f, 0.5f);

                    Color borderColor = border.color;
                    borderColor.a = 1f;
                    border.color = borderColor;
                }
                break;
            case CellStates.Hit:
                ClearColor();
                break;
            case CellStates.Miss:
                ClearColor();
                break;
        }
    }

    private void ClearColor() 
    {
        Color colorC = spriteRenderer.color;
        colorC.a = 0f;
        spriteRenderer.color = colorC;

        Color borderColor = border.color;
        borderColor.a = 0f;
        border.color = borderColor;
    }
}
