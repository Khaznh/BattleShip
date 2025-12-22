using UnityEngine;

public class IPositionPowerUp : IPowerUp
{
    public int x;
    public int y;

    public IPositionPowerUp(int x, int y)
    {
        this.x = x;
        this.y = y;
    }
}
