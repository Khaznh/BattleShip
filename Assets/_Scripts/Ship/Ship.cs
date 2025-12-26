using UnityEngine;

public class Ship
{
    public int length;
    public GridManager gridManager;
    public Color color;

    public Ship(GridManager gridManager, int length, Color color)
    {
        this.length = length;
        this.gridManager = gridManager;
        this.color = color;
    }
}
