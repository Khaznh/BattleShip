using UnityEngine;
using UnityEngine.UI;

public class PlaceShipAState : State
{
    public bool isPlaceDone = false;

    private int counter;
    private int direction; // 0 = horizontal, 1 = vertical

    private Ship ship;

    public PlaceShipAState(FSM fsm) : base(fsm)
    {
    }

    public override void Enter()
    {
        base.Enter();
        Debug.Log("Enter PlaceShipAState");

        counter = 0;
        direction = 0;
        ship = null;
        GameManager.Instance.currentPhase = TurnBasePhase.PlaceShipA;
        GameManager.Instance.boardHolderA.gameObject.SetActive(true);
        GameManager.Instance.boardHolderB.gameObject.SetActive(false);
        GameManager.Instance.playerCurrentName = PlayerName.A;

        GameManager.Instance.playerAText.text = GameManager.Instance.numBulletA.ToString();
        GameManager.Instance.playerBText.text = GameManager.Instance.numBulletB.ToString();

        GameManager.Instance.backgroundB.SetActive(false);
        GameManager.Instance.backgroundA.SetActive(true);

        GameManager.Instance.playerPanelA.GetComponent<CanvasGroup>().alpha = 1f;
        GameManager.Instance.playerPanelB.GetComponent<CanvasGroup>().alpha = 0.5f;

        GameManager.Instance.shipPanelA.GetComponent<InventoryMoveUI>().MoveToGoatPosition();
        GameManager.Instance.shipPanelB.GetComponent<InventoryMoveUI>().MoveToGoatPosition();

        GameManager.Instance.rightPanel.GetComponent<InventoryMoveUI>().MoveToOriginalPosition();
        GameManager.Instance.leftPanel.GetComponent<InventoryMoveUI>().MoveToOriginalPosition();

        GameManager.Instance.playerPanelA.GetComponent<InventoryMoveUI>().MoveToGoatPosition();
        GameManager.Instance.playerPanelB.GetComponent<InventoryMoveUI>().MoveToGoatPosition();
    }

    public override void UpdateLogic()
    {
        base.UpdateLogic();

        if (GameManager.Instance.inputActions.Gameplay.Rotate.WasPressedThisFrame())
        {
            direction = direction == 0 ? 1 : 0;
        }
    }

    public override void Exit()
    {
        base.Exit();
        Debug.Log("Exit PlaceShipAState");
        GameManager.Instance.boardHolderA.SetActive(false);
    }

    public override void HandleCellClicked(GridManager gridManager, int x, int y)
    {
        if (counter >= GameManager.Instance.shipSpawnMax)
        {
            return;
        }

        if (gridManager.playerName != PlayerName.A)
        {
            return;
        }

        if (ship == null)
        {
            ship = ShipManager.Instance.GetFistShip(GameManager.Instance.playerCurrentName);

            if (ship == null)
            {
                return;
            }
        }

        bool canPlaceShip = gridManager.PlaceShip(ship.length, x, y, direction);


        if (canPlaceShip)
        {
            GameObject shipInCell = GameObject.Instantiate(GameManager.Instance.shipCellPrefap, GameManager.Instance.backgroundA.transform);
            shipInCell.GetComponent<ShipView>().Init(ship, gridManager.GetPosOfCellToSpawnShip(ship.length, x, y, direction), direction);

            counter++;
            AlreadyPlaceShip();
        }

        if (counter >= GameManager.Instance.shipSpawnMax)
        {
            isPlaceDone = true;
        }
    }

    private void AlreadyPlaceShip()
    {
        ShipManager.Instance.RemoveShip(ship);
        ship = null;
    }

    public override void HandleCellPreview(GridManager gridManager, int x, int y)
    {
        if (gridManager.playerName != PlayerName.A)
        {
            return;
        }

        if (ship == null)
        {
            ship = ShipManager.Instance.GetFistShip(GameManager.Instance.playerCurrentName);

            if (ship == null)
            {
                return;
            }
        }

        gridManager.ShowPreview(ship.length, x, y, direction);
    }

    public override void HandleCellExitPreview(GridManager gridManager)
    {
        if (gridManager.playerName != PlayerName.A)
        {
            return;
        }
        gridManager.HidePreview();
    }

    public override void PlaceShip(Ship ship)
    {
        base.PlaceShip(ship);
        this.ship = ship;
    }
}
