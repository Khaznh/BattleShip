using UnityEngine;

public class IBombPowerUpData : IPowerUp
{
    public int x;
    public int y;
    public int direction;

    public IBombPowerUpData(int x, int y, int direction)
    {
        this.x = x;
        this.y = y;
        this.direction = direction;
    }
}