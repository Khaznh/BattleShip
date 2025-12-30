using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class ShootingBState : State
{
    private PowerUp currentPowerUp;
    private int direction;

    private bool canShotAnyMore;

    public ShootingBState(FSM fsm) : base(fsm)
    {
    }

    public override void Enter()
    {
        base.Enter();
        Debug.Log("Enter ShootingBState");

        currentPowerUp = null;
        direction = 0;
        canShotAnyMore = true;

        GameManager.Instance.currentPhase = TurnBasePhase.ShottingB;

        GameManager.Instance.boardHolderA.gameObject.SetActive(true);
        GameManager.Instance.boardHolderB.gameObject.SetActive(false);
        GameManager.Instance.playerCurrentName = PlayerName.B;

        GameManager.Instance.backgroundA.SetActive(true);
        GameManager.Instance.backgroundB.SetActive(false);

        GameManager.Instance.playerPanelA.GetComponent<CanvasGroup>().alpha = 0.5f;
        GameManager.Instance.playerPanelB.GetComponent<CanvasGroup>().alpha = 1f;

        GameManager.Instance.rightPanel.GetComponent<InventoryMoveUI>().MoveToGoatPosition();
        GameManager.Instance.leftPanel.GetComponent<InventoryMoveUI>().MoveToGoatPosition();

        GameManager.Instance.gridManagerA.UpdateColorForAllGrid();

        if (GameManager.Instance.gameMode == GameMode.Single)
        {
            GameManager.Instance.StartCoroutine(nameof(ApplyAILogicC));
        }
    }

    public IEnumerator ApplyAILogicC()
    {
        while (canShotAnyMore)
        {
            ApplyAILogic();
            yield return null;
        }

        yield return new WaitForSeconds(1f);
        EndTurn();
    }

    private void ApplyAILogic()
    {
        int x = GameManager.Instance.gridManagerA.width;
        int y = GameManager.Instance.gridManagerA.height;

        int randomX = Random.Range(0, x);
        int randomY = Random.Range(0, y);

        ShootingNormal(GameManager.Instance.gridManagerA, randomX, randomY, false);
    }

    private void EndTurn()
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

        GameManager.Instance.numBulletB = canShotAnyMore ? 1 : 0;
        UpdateUI();
    }

    private void UpdateUI()
    {
        GameManager.Instance.playerBText.text = GameManager.Instance.numBulletB.ToString();
    }

    public override void Exit()
    {
        base.Exit();
        Debug.Log("Exit ShootingBState");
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

        GameObject fireEff = GameObject.Instantiate(GameManager.Instance.firePrefaps, GameManager.Instance.backgroundA.transform);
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

            GameObject missEff = GameObject.Instantiate(GameManager.Instance.missPrefap, GameManager.Instance.backgroundA.transform);
            missEff.transform.position = gridManager.GetCellPos(x, y);
            GameManager.Instance.missB++;
        } else
        {
            GameManager.Instance.hitB++;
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

        if (powerUp.playerName != PlayerName.B)
        {
            return;
        }

        currentPowerUp = powerUp;
    }
}
