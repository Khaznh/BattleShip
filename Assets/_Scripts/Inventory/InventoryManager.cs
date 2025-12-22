using NUnit.Framework;
using System;
using System.Collections.Generic;
using UnityEngine;

public class InventoryManager : Singleton<InventoryManager>
{
    public event Action OnInventoryChanged;

    [SerializeField] public List<PowerUp> powerUps = new List<PowerUp>();

    public void Start()
    {
        AddSampleForTest();
    }

    public void AddSampleForTest()
    {
        powerUps.Add(new BombPowerUp(PlayerName.A));
        powerUps.Add(new MagnifierPowerUp(PlayerName.A));
        powerUps.Add(new PhonePowerUp(PlayerName.A));
        powerUps.Add(new FireUpgradePowerUp(PlayerName.A));
        powerUps.Add(new BombPowerUp(PlayerName.B));
        powerUps.Add(new MagnifierPowerUp(PlayerName.B));
        powerUps.Add(new PhonePowerUp(PlayerName.B));
        powerUps.Add(new FireUpgradePowerUp(PlayerName.B));
        OnInventoryChanged?.Invoke();
    }

    public void AddPowerUp(PowerUp powerUp)
    {
        powerUps.Add(powerUp);
        OnInventoryChanged?.Invoke();
    }

    public PowerUp GetPowerUp(PlayerName playerName, PowerUpType powerUpType)
    {
        foreach (var powerUp in powerUps)
        {
            if (powerUp.powerUpType == powerUpType && powerUp.playerName == playerName)
            {
                return powerUp;
            } 
        }

        return null;
    }

    public void UsePowerUp(PowerUp powerUp)
    {
        powerUps.Remove(powerUp);
        OnInventoryChanged?.Invoke();
    }

    public bool HasPowerUp(PlayerName playerName, PowerUpType powerUpType)
    {
        foreach (var powerUp in powerUps)
        {
            if (powerUp.powerUpType == powerUpType && powerUp.playerName == playerName)
            {
                return true;
            }
        }

        return false;
    }

    public List<PowerUp> GetListOfPowerUps(PlayerName playerName)
    {
        List<PowerUp> playerPowerUps = new List<PowerUp>();

        foreach (var powerUp in powerUps)
        {
            if (powerUp.playerName == playerName)
            {
                playerPowerUps.Add(powerUp);
            }
        }

        return playerPowerUps;
    }
}
