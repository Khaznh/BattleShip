using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

public class GridManager : MonoBehaviour
{
    public PlayerName playerName;

    public int width = 9;
    public int height = 9;

    public CellStates[,] grid;
    public Cell[,] cells;
    public List<Cell> previewCells;

    private bool canPlace;
    private bool canShoot;

    private void Awake()
    {
        grid = new CellStates[width, height];
        cells = new Cell[width, height];
    }

    // direction: 0 = horizontal, 1 = vertical
    public bool PlaceShip(int shipLength, int x, int y, int direction)
    {
        if (!CanPlaceShip(shipLength, x, y, direction))
        {
            return false;
        }

        if (direction == 0)
        {
            grid[x, y] = CellStates.Ship;
            cells[x, y].UpdateColor();
            for (int i = 1; i < shipLength; i++)
            {
                grid[x + i, y] = CellStates.Ship;
                cells[x + i, y].UpdateColor();
            }
        }
        else if (direction == 1)
        {
            grid[x, y] = CellStates.Ship;
            cells[x, y].UpdateColor();
            for (int i = 1; i < shipLength; i++)
            {
                grid[x, y + i] = CellStates.Ship;
                cells[x, y + i].UpdateColor();
            }
        }

        return true;
    }

    private bool CanPlaceShip(int shipLength, int x, int y, int direction)
    {
        if (grid[x, y] != CellStates.Empty)
        {
            return false;
        }

        if (direction == 0)
        {
            for (int i = 1; i < shipLength; i++)
            {
                if (x + i > width - 1)
                {
                    return false;
                }
                else
                {
                    if (grid[x + i, y] != CellStates.Empty)
                    {
                        return false;
                    }
                }
            }
        }
        else if (direction == 1)
        {
            for (int i = 1; i < shipLength; i++)
            {
                if (y + i > height - 1)
                {
                    return false;

                }
                else
                {
                    if (grid[x, y + i] != CellStates.Empty)
                    {
                        return false;
                    }
                }
            }


        }

        return true;
    }

    public void ShowPreview(int shipLength, int x, int y, int direction)
    {
        ClearPreview();

        if (CanPlaceShip(shipLength, x, y, direction))
        {
            canPlace = true;
        }
        else
        {
            canPlace = false;
        }


        if (direction == 0)
        {
            previewCells.Add(cells[x, y]);
            for (int i = 1; i < shipLength; i++)
            {
                if (x + i >= width) break;
                previewCells.Add(cells[x + i, y]);
            }
        }
        else if (direction == 1)
        {
            previewCells.Add(cells[x, y]);
            for (int i = 1; i < shipLength; i++)
            {
                if (y + i >= width) break;
                previewCells.Add(cells[x, y + i]);
            }
        }

        PrintColor();
    }

    public void HidePreview()
    {
        ClearPreview();
    }

    private void PrintColor()
    {
        if (canPlace)
        {
            foreach (Cell cell in previewCells)
            {
                cell.spriteRenderer.color = Color.green;
            }
        }
        else
        {
            foreach (Cell cell in previewCells)
            {
                cell.spriteRenderer.color = Color.red;
            }
        }
    }

    private void ClearPreview()
    {
        foreach (var cell in previewCells)
        {
            cell.UpdateColor();
        }

        previewCells.Clear();
    }

    public void UpdateColorForAllGrid()
    {
        foreach (var cell in cells)
        {
            cell.isPreviewed = false;
            cell.UpdateColor();
        }
    }

    public int GetCellShipRemaining()
    {
        int count = 0;

        foreach (var state in grid)
        {
            if (state == CellStates.Ship)
            {
                count++;
            }
        }

        return count;
    }

    public bool ShootingShip(GridManager gridManager, int x, int y)
    {
        if (grid[x, y] == CellStates.Empty)
        {
            grid[x, y] = CellStates.Miss;
            cells[x, y].UpdateColor();
            return false;
        }

        if (grid[x, y] == CellStates.Ship)
        {
            grid[x, y] = CellStates.Hit;
            SpawnIfPowerUpHit(gridManager, x, y);
            cells[x, y].UpdateColor();
            return true;
        }
        return true;
    }

    public bool ValidForShotting(int x, int y)
    {
        if (grid[x, y] == CellStates.Hit || grid[x, y] == CellStates.Miss)
        {
            return false;
        }

        return true;
    }

    public void ShowShootingPreview(int x, int y)
    {
        ClearPreview();

        if (ValidForShotting(x, y))
        {
            canPlace = true;
        }
        else
        {
            canPlace = false;
        }

        previewCells.Add(cells[x, y]);
        PrintColor();
    }

    public void HideShootingPreview()
    {
        ClearPreview();
    }

    public void ShowBombPowerUpPreview(int x, int y, int direction)
    {
        ClearPreview();

        if (direction == 0)
        {
            for (int i = 0; i <= width - 1; i++)
            {
                if (grid[i, y] == CellStates.Hit || grid[i, y] == CellStates.Miss)
                {
                    continue;
                }

                previewCells.Add(cells[i, y]);
            }
        }
        else if (direction == 1)
        {
            for (int i = 0; i <= height - 1; i++)
            {
                if (grid[x, i] == CellStates.Hit || grid[x, i] == CellStates.Miss)
                {
                    continue;
                }
                previewCells.Add(cells[x, i]);
            }
        }

        PrintColor();
    }

    public void ShowPhonePowerUpPreview(int x, int y, int direction)
    {
        ClearPreview();

        if (direction == 0)
        {
            for (int i = 0; i <= width - 1; i++)
            {
                previewCells.Add(cells[i, y]);
            }
        }
        else if (direction == 1)
        {
            for (int i = 0; i <= height - 1; i++)
            {
                previewCells.Add(cells[x, i]);
            }
        }

        PrintColor();
    }

    public void ShowMagnifierPowerUpPreview(int x, int y)
    {
        ClearPreview();

        for (int iX = -1; iX <= 1; iX++)
        {
            for (int jY = -1; jY <= 1; jY++)
            {
                int rX = x + iX;
                int rY = y + jY;

                if (rX < 0 || rX > width - 1 || rY < 0 || rY > height - 1)
                {
                    continue;
                }

                previewCells.Add(cells[rX, rY]);
            }
        }

        PrintColor();
    }

    public void ShowFireUpgradePowerUpPreview(int x, int y)
    {
        ClearPreview();

        for (int i = -1; i <= 1; i++)
        {
            int rX = x + i;

            if (rX < 0 || rX > width - 1)
            {
                continue;
            }

            previewCells.Add(cells[rX, y]);
        }

        for (int j = -1; j <= 1; j++)
        {
            int rY = y + j;
            if (rY < 0 || rY > height - 1)
            {
                continue;
            }
            previewCells.Add(cells[x, rY]);
        }

        PrintColor();
    }

    public bool BombPowerUpActive(GridManager gridManager, int x, int y, int direction)
    {
        bool isHit = false;

        if (direction == 0)
        {
            for (int i = 0; i <= width - 1; i++)
            {
                if (grid[i, y] == CellStates.Hit || grid[i, y] == CellStates.Miss)
                {
                    continue;
                }

                if (grid[i, y] == CellStates.Ship)
                {
                    grid[i, y] = CellStates.Hit;
                    SpawnIfPowerUpHit(gridManager, i, y);
                    cells[i, y].UpdateColor();
                    isHit = true;

                }
                else if (grid[i, y] == CellStates.Empty)
                {
                    grid[i, y] = CellStates.Miss;
                    cells[i, y].UpdateColor();
                }
            }
        }
        else if (direction == 1)
        {
            for (int i = 0; i <= height - 1; i++)
            {
                if (grid[x, i] == CellStates.Hit || grid[x, i] == CellStates.Miss)
                {
                    continue;
                }

                if (grid[x, i] == CellStates.Ship)
                {
                    grid[x, i] = CellStates.Hit;
                    SpawnIfPowerUpHit(gridManager, x, i);
                    cells[x, i].UpdateColor();
                    isHit = true;

                }
                else if (grid[x, i] == CellStates.Empty)
                {
                    grid[x, i] = CellStates.Miss;
                    cells[x, i].UpdateColor();
                }
            }
        }

        return isHit;
    }

    public int PhonePowerUpActive(int x, int y, int direction)
    {
        int count = 0;

        if (direction == 0)
        {
            for (int i = 0; i <= width - 1; i++)
            {
                if (grid[i, y] == CellStates.Ship)
                {
                    count++;

                }
            }
        }
        else if (direction == 1)
        {
            for (int i = 0; i <= height - 1; i++)
            {
                if (grid[x, i] == CellStates.Ship)
                {
                    count++;
                }
            }
        }

        return count;
    }

    public List<Cell> MagnifierPowerUpActive(int x, int y)
    {
        List<Cell> revealedCells = new List<Cell>();

        for (int iX = -1; iX <= 1; iX++)
        {
            for (int jY = -1; jY <= 1; jY++)
            {
                int rX = x + iX;
                int rY = y + jY;

                if (rX < 0 || rX > width - 1 || rY < 0 || rY > height - 1)
                {
                    continue;
                }

                revealedCells.Add(cells[rX, rY]);
            }
        }

        return revealedCells;
    }

    public void FireUpgradePowerUpActive(GridManager gridManager, int x, int y)
    {
        for (int i = -1; i <= 1; i++)
        {
            int rX = x + i;

            if (rX < 0 || rX > width - 1)
            {
                continue;
            }

            ShootingShip(gridManager, rX, y);
        }

        for (int j = -1; j <= 1; j++)
        {
            int rY = y + j;
            if (rY < 0 || rY > height - 1)
            {
                continue;
            }
            ShootingShip(gridManager, x, rY);
        }
    }

    public Vector2 GetPosOfCellToSpawnShip(int shipLength, int x, int y, int dir)
    {
        if (dir == 0)
        {
            Vector2 currCell = cells[x, y].transform.position;
            Vector2 endCell = cells[x + shipLength - 1, y].transform.position;

            return (currCell + endCell) / 2;
        }
        else if (dir == 1)
        {
            Vector2 currCell = cells[x, y].transform.position;
            Vector2 endCell = cells[x, y + shipLength - 1].transform.position;

            return (currCell + endCell) / 2;
        }

        return Vector2.zero;
    }

    public Vector2 GetCellPos(int x, int y)
    {
        return cells[x, y].transform.position;
    }

    private void SpawnIfPowerUpHit(GridManager gridManager, int x, int y)
    {
        if (GameManager.Instance.playerCurrentName == PlayerName.A)
        {
            GameObject hitEff = GameObject.Instantiate(GameManager.Instance.smokePrefaps, GameManager.Instance.backgroundB.transform);
            hitEff.transform.position = gridManager.GetCellPos(x, y);
        }
        else
        {
            GameObject hitEff = GameObject.Instantiate(GameManager.Instance.smokePrefaps, GameManager.Instance.backgroundA.transform);
            hitEff.transform.position = gridManager.GetCellPos(x, y);
        }
    }
}
