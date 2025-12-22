using UnityEngine;

public class Cell : MonoBehaviour
{
    public int x;
    public int y;

    public GridManager gridManager;
    public SpriteRenderer spriteRenderer;

    public bool isPreviewed = false;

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
        //switch (gridManager.grid[x, y])
        //{
        //    case CellStates.Empty:
        //        spriteRenderer.color = Color.blue;
        //        break;
        //    case CellStates.Ship:
        //        spriteRenderer.color = Color.black;
        //        break;
        //    case CellStates.Hit:
        //        spriteRenderer.color = Color.gray;
        //        break;
        //    case CellStates.Miss:
        //        spriteRenderer.color = Color.cyan;
        //        break;
        //}

        switch (gridManager.grid[x, y])
        {
            case CellStates.Empty:
                spriteRenderer.color = new Color(0.1f, 0.2f, 0.5f);
                break;
            case CellStates.Ship:
                if (GameManager.Instance.fsm.currentState == GameManager.Instance.placeShipAState || GameManager.Instance.fsm.currentState == GameManager.Instance.placeShipBState || isPreviewed)
                {
                    spriteRenderer.color = Color.black;
                } else
                {
                    spriteRenderer.color = new Color(0.1f, 0.2f, 0.5f);
                }
                break;
            case CellStates.Hit:
                spriteRenderer.color = Color.red;
                break;
            case CellStates.Miss:
                spriteRenderer.color = Color.cyan;
                break;
        }
    }
}
