using System.Runtime.ConstrainedExecution;
using UnityEngine;

public class PlaceShipBState : State
{
    public bool isPlaceDone;

    private int counter;
    private int direction; // 0 = horizontal, 1 = vertical

    private Ship ship;

    public PlaceShipBState(FSM fsm) : base(fsm)
    {
    }

    public override void Enter()
    {
        base.Enter();
        Debug.Log("Enter PlaceShipBState");

        counter = 0;
        direction = 0;
        isPlaceDone = false;

        GameManager.Instance.currentPhase = TurnBasePhase.PlaceShipB;
        GameManager.Instance.boardHolderA.gameObject.SetActive(false);
        GameManager.Instance.boardHolderB.gameObject.SetActive(true);
        GameManager.Instance.playerCurrentName = PlayerName.B;
        GameManager.Instance.backgroundB.SetActive(true);
        GameManager.Instance.backgroundA.SetActive(false);

        GameManager.Instance.playerPanelA.GetComponent<CanvasGroup>().alpha = 0.5f;
        GameManager.Instance.playerPanelB.GetComponent<CanvasGroup>().alpha = 1f;

        GameManager.Instance.rightPanel.GetComponent<InventoryMoveUI>().MoveToOriginalPosition();
        GameManager.Instance.leftPanel.GetComponent<InventoryMoveUI>().MoveToOriginalPosition();

        if (GameManager.Instance.gameMode == GameMode.Single)
        {
            while (counter < GameManager.Instance.shipSpawnMax)
            {
                ApplyAIPlaceLogic();
            }

            EndAITurn();
        }
    }

    private void ApplyAIPlaceLogic()
    {
        int x = GameManager.Instance.gridManagerA.width;
        int y = GameManager.Instance.gridManagerA.height;

        int randomX = Random.Range(0, x);
        int randomY = Random.Range(0, y);

        int randomDir = Random.Range(0, 2);

        ship = ShipManager.Instance.GetFistShip(GameManager.Instance.playerCurrentName);

        bool canPlaceShip = GameManager.Instance.gridManagerB.PlaceShip(ship.length, randomX, randomY, randomDir);

        if (canPlaceShip)
        {
            GameObject shipInCell = GameObject.Instantiate(GameManager.Instance.shipCellPrefap, GameManager.Instance.backgroundB.transform);
            shipInCell.GetComponent<ShipView>().Init(ship, GameManager.Instance.gridManagerA.GetPosOfCellToSpawnShip(ship.length, randomX, randomY, randomDir), randomDir);

            AlreadyPlaceShip();
            counter++;
        }
    }

    private void EndAITurn()
    {
        GameManager.Instance.fsm.ChangeState(GameManager.Instance.shottingAState);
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
        Debug.Log("Exit PlaceShipBState");
        GameManager.Instance.boardHolderB.SetActive(false);
    }

    public override void HandleCellClicked(GridManager gridManager, int x, int y)
    {
        if (counter >= GameManager.Instance.shipSpawnMax)
        {
            return;
        }

        if (gridManager.playerName != PlayerName.B)
        {
            return;
        }

        if (ship == null)
        {
            ship = ShipManager.Instance.GetFistShip(GameManager.Instance.playerCurrentName);
        }

        bool canPlaceShip = gridManager.PlaceShip(ship.length, x, y, direction);

        if (canPlaceShip)
        {
            GameObject shipInCell = GameObject.Instantiate(GameManager.Instance.shipCellPrefap, GameManager.Instance.backgroundB.transform);
            shipInCell.GetComponent<ShipView>().Init(ship, gridManager.GetPosOfCellToSpawnShip(ship.length, x, y, direction), direction);

            AlreadyPlaceShip();
            counter++;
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
        if (gridManager.playerName != PlayerName.B)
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
        if (gridManager.playerName != PlayerName.B)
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
