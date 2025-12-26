using UnityEngine;

public class UIDatabase : Singleton<UIDatabase>
{
    public Sprite bomb;
    public Sprite fire;
    public Sprite magnifier;
    public Sprite phone;

    public Sprite tinyShipRed;
    public Sprite smallShipRed;
    public Sprite mediumShipRed;
    public Sprite largeShipRed;

    public Sprite tinyShipBlue;
    public Sprite smallShipBlue;
    public Sprite mediumShipBlue;
    public Sprite largeShipBlue;

    public Sprite GetSprite(PowerUpType powerUpType)
    {
        switch (powerUpType)
        {
            case PowerUpType.Bomb:
                return bomb;
            case PowerUpType.FireUpgrade:
                return fire;
            case PowerUpType.Magnifier:
                return magnifier;
            case PowerUpType.Phone:
                return phone;
        }

        return null;
    }

    public Sprite GetSprite(Ship ship)
    {
        switch (ship.length)
        {
            case 2:
                if (ship.color == Color.red)
                {
                    return tinyShipRed;
                }
                if (ship.color == Color.blue)
                {
                    return tinyShipBlue;
                }

                break;
            case 3:
                if (ship.color == Color.red)
                {
                    return smallShipRed;
                }
                if (ship.color == Color.blue)
                {
                    return smallShipBlue;
                }

                break;
            case 4:
                if (ship.color == Color.red)
                {
                    return mediumShipRed;
                }
                if (ship.color == Color.blue)
                {
                    return mediumShipBlue;
                }

                break;
            case 5:
                if (ship.color == Color.red)
                {
                    return largeShipRed;
                }
                if (ship.color == Color.blue)
                {
                    return largeShipBlue;
                }

                break;
        }

        return null;
    }
}
