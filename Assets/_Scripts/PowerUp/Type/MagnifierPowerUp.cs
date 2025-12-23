using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

public class MagnifierPowerUp : PowerUp
{
    public MagnifierPowerUp(PlayerName playerName) : base(playerName)
    {
        powerUpType = PowerUpType.Magnifier;
        powerUpCategory = PowerUpCategory.Support;
    }

    public override bool Active(GridManager gridManager, IPowerUp data)
    {
        var magnifierData = data as IPositionPowerUp;
        List<Cell> list = gridManager.MagnifierPowerUpActive(magnifierData.x, magnifierData.y);
        
        foreach(var cell in list)
        {
            cell.isPreviewed = true;
            cell.UpdateColor();
        }

        return true;
    }

    public override void Preview(GridManager gridManager, IPowerUp data)
    {
        IPositionPowerUp powerUpData = data as IPositionPowerUp;
        gridManager.ShowMagnifierPowerUpPreview(powerUpData.x, powerUpData.y);
    }
}
