using UnityEngine;

public class UIDatabase : Singleton<UIDatabase>
{
    public Sprite bomb;
    public Sprite fire;
    public Sprite magnifier;
    public Sprite phone;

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
}
