using UnityEngine;

public class ShootingBState : State
{
    private PowerUp currentPowerUp;

    public ShootingBState(FSM fsm) : base(fsm)
    {
    }

    public override void Enter()
    {
        base.Enter();
        Debug.Log("Enter ShootingBState");

        currentPowerUp = null;

        GameManager.Instance.currentPhase = TurnBasePhase.ShottingB;

        GameManager.Instance.boardHolderA.gameObject.SetActive(true);
        GameManager.Instance.boardHolderB.gameObject.SetActive(false);

        GameManager.Instance.gridManagerA.UpdateColorForAllGrid();
    }

    public override void Exit()
    {
        base.Exit();
        Debug.Log("Exit ShootingBState");
    }

    public override void HandleCellClicked(GridManager gridManager, int x, int y)
    {
        base.HandleCellClicked(gridManager, x, y);

        bool canHit = gridManager.ValidForShotting(x, y);

        if (!canHit)
        {
            return;
        }

        bool isHit = gridManager.ShootingShip(x, y);

        if (gridManager.GetCellShipRemaining() == 0)
        {
            GameManager.Instance.fsm.ChangeState(GameManager.Instance.gameOverState);
        }

        if (!isHit)
        {
            GameManager.Instance.fsm.ChangeState(GameManager.Instance.shottingAState);
        }
    }

    public override void HandleCellPreview(GridManager gridManager, int x, int y)
    {
        gridManager.ShowShootingPreview(x, y);
    }

    public override void HandleCellExitPreview(GridManager gridManager)
    {
        gridManager.HideShootingPreview();
    }
}
