using UnityEngine;

public class GridSpawnerCenter : MonoBehaviour
{
    public GameObject gridManager;

    private int width;
    private int height;

    public float offsetX = 0.3f;
    public float offsetY = 0.3f;
    public float cellWidth = 1f;

    public GameObject cellPrefab;

    private int centerX;
    private int centerY;

    private int indexX;
    private int indexY;

    private void Awake()
    {
        if (gridManager == null)
        {
            Debug.LogError("GridManager reference is not set in GridSpawnerCenter.");
        }

        GameObject gridManagerForPlayerA = Instantiate(gridManager);
        GameManager.Instance.gridManagerA = gridManagerForPlayerA.GetComponent<GridManager>();
        GameManager.Instance.gridManagerA.playerName = PlayerName.A;

        GameObject gridManagerForPlayerB = Instantiate(gridManager);
        GameManager.Instance.gridManagerB = gridManagerForPlayerB.GetComponent<GridManager>();
        GameManager.Instance.gridManagerB.playerName = PlayerName.B;

        SpawnABroad();
        SpawnBBroad();
    }

    private void SpawnABroad()
    {
        width = GameManager.Instance.gridManagerA.width;
        height = GameManager.Instance.gridManagerA.height;

        centerX = (width - 1) / 2;
        centerY = (height - 1) / 2;

        indexX = 0;
        indexY = 0;

        for (int i = -centerX; i <= centerX; i++)
        {
            for (int j = -centerY; j <= centerY; j++)
            {
                GameObject cell = Instantiate(cellPrefab);
                cell.transform.position = new Vector3(i * (offsetX + cellWidth), j * (offsetY + cellWidth), 0);
                Cell cellComponent = cell.GetComponent<Cell>();
                cellComponent.x = indexX;
                cellComponent.y = indexY;
                cellComponent.gridManager = GameManager.Instance.gridManagerA;
                GameManager.Instance.gridManagerA.cells[indexX, indexY] = cellComponent;
                cell.transform.parent = GameManager.Instance.boardHolderA.transform;

                indexY++;
            }
            indexY = 0;
            indexX++;
        }
    }

    private void SpawnBBroad()
    {
        width = GameManager.Instance.gridManagerB.width;
        height = GameManager.Instance.gridManagerB.height;

        centerX = (width - 1) / 2;
        centerY = (height - 1) / 2;

        indexX = 0;
        indexY = 0;

        for (int i = -centerX; i <= centerX; i++)
        {
            for (int j = -centerY; j <= centerY; j++)
            {
                GameObject cell = Instantiate(cellPrefab);
                cell.transform.position = new Vector3(i * (offsetX + cellWidth), j * (offsetY + cellWidth), 0);
                Cell cellComponent = cell.GetComponent<Cell>();
                cellComponent.x = indexX;
                cellComponent.y = indexY;
                cellComponent.gridManager = GameManager.Instance.gridManagerB;
                GameManager.Instance.gridManagerB.cells[indexX, indexY] = cellComponent;
                cell.transform.parent = GameManager.Instance.boardHolderB.transform;

                indexY++;
            }
            indexY = 0;
            indexX++;
        }
    }
}
