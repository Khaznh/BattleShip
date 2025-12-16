using UnityEngine;

public class Cell : MonoBehaviour
{
    public int x;
    public int y;

    public GridManager gridManager;
    public SpriteRenderer spriteRenderer;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    private void Start()
    {
        UpdateColor();
    }

    private void OnMouseDown()
    {
        GameManager.Instance.HandleCellClicked(gridManager, x, y);
        UpdateColor();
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
                spriteRenderer.color = Color.blue;
                break;
            case CellStates.Ship:
                spriteRenderer.color = Color.black;
                break;
            case CellStates.Hit:
                spriteRenderer.color = Color.gray;
                break;
            case CellStates.Miss:
                spriteRenderer.color = Color.black;
                break;
        }
    }
}
