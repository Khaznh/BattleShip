using UnityEngine;

public class FireUpgradePowerUp : PowerUp
{
    public FireUpgradePowerUp(PlayerName playerName) : base(playerName)
    {
        powerUpType = PowerUpType.FireUpgrade;
        powerUpCategory = PowerUpCategory.Attack;
    }

    public override bool Active(GridManager gridManager, IPowerUp data)
    {
        IPositionPowerUp powerUpData = data as IPositionPowerUp;
        gridManager.FireUpgradePowerUpActive(gridManager, powerUpData.x, powerUpData.y);

        return true;
    }

    public override void Preview(GridManager gridManager, IPowerUp data)
    {
        IPositionPowerUp powerUpData = data as IPositionPowerUp;
        gridManager.ShowFireUpgradePowerUpPreview(powerUpData.x, powerUpData.y);
    }
}
