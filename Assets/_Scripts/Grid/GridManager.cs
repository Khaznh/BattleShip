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

        Debug.Log("A");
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
}
