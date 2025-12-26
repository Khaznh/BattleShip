using NUnit.Framework;
using System;
using System.Collections.Generic;
using UnityEngine;

public class ShipManager : Singleton<ShipManager>
{
    public event Action OnShipListChanged;

    public List<Ship> currentShip = new List<Ship>();

    private void Start()
    {
        SpawnShip();
    }

    private void SpawnShip()
    {
        Ship tinyShipA = new Ship(GameManager.Instance.gridManagerA, 2, Color.red);
        Ship smallShipA1 = new Ship(GameManager.Instance.gridManagerA, 3, Color.red);
        Ship smallShipA2 = new Ship(GameManager.Instance.gridManagerA, 3, Color.red);
        Ship mediumShipA = new Ship(GameManager.Instance.gridManagerA, 4, Color.red);
        Ship largeShipA = new Ship(GameManager.Instance.gridManagerA, 5, Color.red);

        Ship tinyShipB = new Ship(GameManager.Instance.gridManagerB, 2, Color.blue);
        Ship smallShipB1 = new Ship(GameManager.Instance.gridManagerB, 3, Color.blue);
        Ship smallShipB2 = new Ship(GameManager.Instance.gridManagerB, 3, Color.blue);
        Ship mediumShipB = new Ship(GameManager.Instance.gridManagerB, 4, Color.blue);
        Ship largeShipB = new Ship(GameManager.Instance.gridManagerB, 5, Color.blue);

        currentShip.Add(tinyShipA);
        currentShip.Add(smallShipA1);
        currentShip.Add(smallShipA2);
        currentShip.Add(mediumShipA);
        currentShip.Add(largeShipA);

        currentShip.Add(tinyShipB);
        currentShip.Add(smallShipB1);
        currentShip.Add(smallShipB2);
        currentShip.Add(mediumShipB);
        currentShip.Add(largeShipB);

        OnShipListChanged?.Invoke();
    }

    public List<Ship> GetListShipForPlayer(PlayerName playerName)
    {
        List<Ship> playerShips = new List<Ship>();

        foreach (var ship in currentShip)
        {
            if (ship.gridManager.playerName == playerName)
            {
                playerShips.Add(ship);
            }
        }

        return playerShips;
    }

    public Ship GetFistShip(PlayerName playerName)
    {
        foreach (var ship in currentShip)
        {
            if (ship.gridManager.playerName == playerName)
            {
                return ship;
            }
        }

        return null;
    }

    public void AddShip(Ship ship)
    {
        currentShip.Add(ship);
        OnShipListChanged?.Invoke();
    }

    public void RemoveShip(Ship ship)
    {
        currentShip.Remove(ship);
        OnShipListChanged?.Invoke();
    }
}
