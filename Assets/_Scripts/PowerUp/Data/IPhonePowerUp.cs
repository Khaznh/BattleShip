using UnityEngine;

public class IPhonePowerUp : IPowerUp
{
    public int x;
    public int y;
    public int direction;

    public IPhonePowerUp(int x, int y, int direction)
    {
        this.x = x;
        this.y = y;
        this.direction = direction;
    }
}
