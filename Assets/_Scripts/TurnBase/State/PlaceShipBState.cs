using UnityEngine;

public class PlaceShipBState : State
{
    private int counter;
    private int direction; // 0 = horizontal, 1 = vertical

    public PlaceShipBState(FSM fsm) : base(fsm)
    {
    }

    public override void Enter()
    {
        base.Enter();
        Debug.Log("Enter PlaceShipBState");

        counter = 0;
        direction = 0;

        GameManager.Instance.currentPhase = TurnBasePhase.PlaceShipB;
        GameManager.Instance.boardHolderA.gameObject.SetActive(false);
        GameManager.Instance.boardHolderB.gameObject.SetActive(true);
        GameManager.Instance.playerCurrentName = PlayerName.B;

        GameManager.Instance.rightPanel.GetComponent<InventoryMoveUI>().MoveToOriginalPosition();
        GameManager.Instance.leftPanel.GetComponent<InventoryMoveUI>().MoveToOriginalPosition();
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
        if (gridManager.playerName != PlayerName.B)
        {
            return;
        }

        bool canPlaceShip = gridManager.PlaceShip(2, x, y, direction);

        if (canPlaceShip)
        {
            counter++;
        }

        if (counter >= GameManager.Instance.shipSpawnMax)
        {
            GameManager.Instance.fsm.ChangeState(GameManager.Instance.shottingAState);
        }
    }

    public override void HandleCellPreview(GridManager gridManager, int x, int y)
    {
        if (gridManager.playerName != PlayerName.B)
        {
            return;
        }
        
        gridManager.ShowPreview(2, x, y, direction);
    }

    public override void HandleCellExitPreview(GridManager gridManager)
    {
        if (gridManager.playerName != PlayerName.B)
        {
            return;
        }
        gridManager.HidePreview();
    }
}
