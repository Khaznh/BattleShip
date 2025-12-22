using UnityEngine;

public class ShottingAState : State
{
    private PowerUp currentPowerUp;
    private int direction;

    public ShottingAState(FSM fsm) : base(fsm)
    {
    }

    public override void Enter()
    {
        base.Enter();
        Debug.Log("Enter ShottingAState");

        currentPowerUp = null;
        direction = 0;

        GameManager.Instance.currentPhase = TurnBasePhase.ShottingA;
        GameManager.Instance.boardHolderA.gameObject.SetActive(false);
        GameManager.Instance.boardHolderB.gameObject.SetActive(true);

        GameManager.Instance.gridManagerB.UpdateColorForAllGrid();
    }

    public override void Exit()
    {
        base.Exit();
        Debug.Log("Exit ShottingAState");
    }

    public override void HandleCellClicked(GridManager gridManager, int x, int y)
    {
        base.HandleCellClicked(gridManager, x, y);
        bool isHit = false;


        bool canHit = gridManager.ValidForShotting(x, y);

        if (!canHit)
        {
            return;
        }

        isHit = gridManager.ShootingShip(x, y);




        if (gridManager.GetCellShipRemaining() == 0)
        {
            GameManager.Instance.fsm.ChangeState(GameManager.Instance.gameOverState);
        }

        if (!isHit)
        {
            GameManager.Instance.fsm.ChangeState(GameManager.Instance.shottingBState);
        }
    }

    public override void HandleCellPreview(GridManager gridManager, int x, int y)
    {
        if (currentPowerUp == null)
        {
            gridManager.ShowShootingPreview(x, y);
            return;
        }

        if (currentPowerUp.powerUpType == PowerUpType.Phone)
        {
            currentPowerUp.Preview(gridManager, new IPhonePowerUp(x, y, direction));
        }
        else if (currentPowerUp.powerUpType == PowerUpType.Bomb)
        {
            currentPowerUp.Preview(gridManager, new IBombPowerUpData(x, y, direction));
        }
        else
        {
            currentPowerUp.Preview(gridManager, new IPositionPowerUp(x, y));
        }
    }

    public override void HandleCellExitPreview(GridManager gridManager)
    {
        gridManager.HideShootingPreview();
    }

    public override void UsePowerUp(PowerUp powerUp)
    {
        base.UsePowerUp(powerUp);

        if (powerUp.playerName != PlayerName.A)
        {
            return;
        }

        currentPowerUp = powerUp;
    }
}
