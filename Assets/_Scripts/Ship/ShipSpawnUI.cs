using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

public class ShipSpawnUI : MonoBehaviour
{
    [SerializeField] private GameObject shipPrefaps;

    [SerializeField] private Transform playerASpawnPoint;
    [SerializeField] private Transform playerBSpawnPoint;

    private List<Ship> playerAShip = new();
    private List<Ship> playerBShip = new();

    private void Start()
    {
        ShipManager.Instance.OnShipListChanged += UpdateUI;
        UpdateUI();
    }

    private void OnDisable()
    {
        ShipManager.Instance.OnShipListChanged -= UpdateUI;
    }

    private void UpdateUI()
    {
        playerAShip = ShipManager.Instance.GetListShipForPlayer(PlayerName.A);
        playerBShip = ShipManager.Instance.GetListShipForPlayer(PlayerName.B);

        SpawnShip(playerAShip,playerASpawnPoint);
        SpawnShip(playerBShip,playerBSpawnPoint);
    }

    private void SpawnShip( List<Ship> listShip,Transform transformContainer)
    {
        ClearButton(transformContainer);

        foreach (var ship in listShip)
        {
            GameObject shipIns = Instantiate(shipPrefaps);
            shipIns.transform.SetParent(transformContainer, false);
            shipIns.GetComponent<ShipSlot>().Init(ship);
        }
    }

    private void ClearButton(Transform transformContainer)
    {
        foreach (Transform child in transformContainer)
        {
            Destroy(child.gameObject);
        }
    }
}
