using UnityEngine;
using UnityEngine.UI;
using UnityEngine.UIElements;

public class ShottingAState : State
{
    private PowerUp currentPowerUp;
    private int direction;
    private bool canShotAnyMore;

    public ShottingAState(FSM fsm) : base(fsm)
    {
    }

    public override void Enter()
    {
        base.Enter();
        Debug.Log("Enter ShottingAState");

        currentPowerUp = null;
        direction = 0;
        canShotAnyMore = true;

        GameManager.Instance.currentPhase = TurnBasePhase.ShottingA;
        GameManager.Instance.boardHolderA.gameObject.SetActive(false);
        GameManager.Instance.boardHolderB.gameObject.SetActive(true);
        GameManager.Instance.playerCurrentName = PlayerName.A;


        GameManager.Instance.numBulletA = 1;

        GameManager.Instance.backgroundA.SetActive(false);
        GameManager.Instance.backgroundB.SetActive(true);

        GameManager.Instance.playerPanelA.GetComponent<CanvasGroup>().alpha = 1f;
        GameManager.Instance.playerPanelB.GetComponent<CanvasGroup>().alpha = 0.5f;

        GameManager.Instance.rightPanel.GetComponent<InventoryMoveUI>().MoveToGoatPosition();
        GameManager.Instance.leftPanel.GetComponent<InventoryMoveUI>().MoveToGoatPosition();

        GameManager.Instance.shipPanelA.GetComponent<InventoryMoveUI>().MoveToOriginalPosition();
        GameManager.Instance.shipPanelB.GetComponent<InventoryMoveUI>().MoveToOriginalPosition();

        GameManager.Instance.gridManagerB.UpdateColorForAllGrid();
    }

    public override void UpdateLogic()
    {
        base.UpdateLogic();

        if (GameManager.Instance.inputActions.Gameplay.Rotate.WasPressedThisFrame())
        {
            direction = direction == 0 ? 1 : 0;
        }

        GameManager.Instance.numBulletA = canShotAnyMore ? 1 : 0;
        UpdateUI();
    }

    private void UpdateUI()
    {
        GameManager.Instance.playerAText.text = GameManager.Instance.numBulletA.ToString();
    }

    public override void Exit()
    {
        base.Exit();
        Debug.Log("Exit ShottingAState");
    }

    public override void HandleCellClicked(GridManager gridManager, int x, int y)
    {
        if (!canShotAnyMore)
        {
            return;
        }

        base.HandleCellClicked(gridManager, x, y);
        bool isHit = false;

        if (currentPowerUp == null)
        {
            ShootingNormal(gridManager, x, y, isHit);
            return;
        }

        if (currentPowerUp.powerUpCategory == PowerUpCategory.Support)
        {
            if (currentPowerUp.powerUpType == PowerUpType.Phone)
            {
                currentPowerUp.Active(gridManager, new IPhonePowerUp(x, y, direction));
            }
            else if (currentPowerUp.powerUpType == PowerUpType.Magnifier)
            {
                currentPowerUp.Active(gridManager, new IPositionPowerUp(x, y));
            }

            UseAndCleanPowerUp();
            return;
        }

        if (currentPowerUp.powerUpCategory == PowerUpCategory.Attack)
        {
            if (currentPowerUp.powerUpType == PowerUpType.Bomb)
            {
                currentPowerUp.Active(gridManager, new IBombPowerUpData(x, y, direction));
            }
            else if (currentPowerUp.powerUpType == PowerUpType.FireUpgrade)
            {
                currentPowerUp.Active(gridManager, new IPositionPowerUp(x, y));
            }

            UseAndCleanPowerUp();

            if (gridManager.GetCellShipRemaining() == 0)
            {
                GameManager.Instance.gameOverState.winner = GameManager.Instance.playerCurrentName;
                GameManager.Instance.fsm.ChangeState(GameManager.Instance.gameOverState);
                return;
            }
            else
            {
                canShotAnyMore = false;
            }
        }
    }

    private void UseAndCleanPowerUp()
    {
        InventoryManager.Instance.UsePowerUp(currentPowerUp);
        currentPowerUp = null;
    }

    private void ShootingNormal(GridManager gridManager, int x, int y, bool isHit)
    {
        bool canHit = gridManager.ValidForShotting(x, y);

        if (!canHit)
        {
            return;
        }

        GameObject fireEff = GameObject.Instantiate(GameManager.Instance.firePrefaps, GameManager.Instance.backgroundB.transform);
        fireEff.transform.position = gridManager.GetCellPos(x, y);
        isHit = gridManager.ShootingShip(gridManager, x, y);



        if (gridManager.GetCellShipRemaining() == 0)
        {
            GameManager.Instance.gameOverState.winner = GameManager.Instance.playerCurrentName;
            GameManager.Instance.fsm.ChangeState(GameManager.Instance.gameOverState);
            return;
        }

        if (!isHit)
        {
            canShotAnyMore = false;

            GameObject missEff = GameObject.Instantiate(GameManager.Instance.missPrefap, GameManager.Instance.backgroundB.transform);
            missEff.transform.position = gridManager.GetCellPos(x, y);
            GameManager.Instance.missA++;
        } else
        {
            GameManager.Instance.hitA++;
        }
    }

    public override void HandleCellPreview(GridManager gridManager, int x, int y)
    {
        if (!canShotAnyMore)
        {
            return;
        }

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

        Debug.Log("AAA");
        currentPowerUp = powerUp;
    }
}
