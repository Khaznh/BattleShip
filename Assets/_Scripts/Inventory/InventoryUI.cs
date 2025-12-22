using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class InventoryUI : MonoBehaviour
{
    [SerializeField] private GameObject powerUpButtonPrefab;

    [SerializeField] private GameObject playerAContainer;
    [SerializeField] private GameObject playerBContainer;

    private List<PowerUp> playerAPowerUps = new List<PowerUp>();
    private List<PowerUp> playerBPowerUps = new List<PowerUp>();

    private void Awake()
    {
        if (powerUpButtonPrefab == null || playerAContainer == null || playerBContainer == null)
        {
            Debug.LogError("InventoryUI: One or more serialized fields are not assigned in the inspector.");
            return; 
        }
    }

    private void OnDisable()
    {
        InventoryManager.Instance.OnInventoryChanged -= RefreshUI;
    }

    private void Start()
    {
        InventoryManager.Instance.OnInventoryChanged += RefreshUI;
        RefreshUI();
    }

    private void RefreshUI()
    {
        playerAPowerUps = InventoryManager.Instance.GetListOfPowerUps(PlayerName.A);
        playerBPowerUps = InventoryManager.Instance.GetListOfPowerUps(PlayerName.B);

        SpawnInventoryButtons(playerAPowerUps, playerAContainer);
        SpawnInventoryButtons(playerBPowerUps, playerBContainer);
    }

    private void SpawnInventoryButtons(List<PowerUp> powerUps, GameObject container)
    {
        ClearInventoryButtons(container);
        
        foreach (PowerUp powerUp in powerUps)
        {
            GameObject power = Instantiate(powerUpButtonPrefab);
            power.transform.SetParent(container.transform, false);
            power.GetComponent<InventorySlot>().Init(powerUp);
        }
    }

    private void ClearInventoryButtons(GameObject container)
    {
        foreach (Transform child in container.transform)
        {
            Destroy(child.gameObject);
        }
    }
}
