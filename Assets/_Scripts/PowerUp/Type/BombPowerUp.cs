using UnityEngine;

public class BombPowerUp : PowerUp
{
    public BombPowerUp(PlayerName playerName) : base(playerName)
    {
        powerUpType = PowerUpType.Bomb;
        powerUpCategory = PowerUpCategory.Attack;
    }

    public override bool Active(GridManager gridManager, IPowerUp data)
    {
        var bombData = data as IBombPowerUpData;
        return gridManager.BombPowerUpActive(gridManager, bombData.x, bombData.y, bombData.direction);
    }

    public override void Preview(GridManager gridManager, IPowerUp data)
    {
        IBombPowerUpData powerUpData = data as IBombPowerUpData;
        gridManager.ShowBombPowerUpPreview(powerUpData.x, powerUpData.y, powerUpData.direction);
    }
}
