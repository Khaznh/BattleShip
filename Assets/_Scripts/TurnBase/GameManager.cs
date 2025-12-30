using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class GameManager : Singleton<GameManager>
{
    public TurnBasePhase currentPhase = TurnBasePhase.PlaceShipA;

    public GameMode gameMode;

    public GameObject boardHolderA;
    public GameObject boardHolderB;

    public GameObject rightPanel;
    public GameObject leftPanel;

    public GameObject shipPanelA;
    public GameObject shipPanelB;

    public GameObject background;
    public GameObject backgroundA;
    public GameObject backgroundB;

    public GameObject playerPanelA;
    public GameObject playerPanelB;

    public TextMeshProUGUI playerAText;
    public TextMeshProUGUI playerBText;

    public GameObject gameOverPanelA;
    public GameObject gameOverPanelB;

    public GridManager gridManagerA;
    public GridManager gridManagerB;

    public int shipSpawnMax = 5;

    public FSM fsm;

    public PlaceShipAState placeShipAState;
    public PlaceShipBState placeShipBState;
    public ShottingAState shottingAState;
    public ShootingBState shottingBState;
    public GameOverState gameOverState;

    public PlayerInput inputActions;
    public PlayerName playerCurrentName;
    public GameObject shipCellPrefap;
    public GameObject smokePrefaps;
    public GameObject firePrefaps;
    public GameObject missPrefap;

    public int numBulletA = 0;
    public int numBulletB = 0;

    //stats
    public int missA = 0;
    public int missB = 0;

    public int hitA = 0;
    public int hitB = 0;


    public override void Awake()
    {
        base.Awake();

        inputActions = new PlayerInput();
        fsm = new FSM();

        placeShipAState = new PlaceShipAState(fsm);
        placeShipBState = new PlaceShipBState(fsm);
        shottingAState = new ShottingAState(fsm);
        shottingBState = new ShootingBState(fsm);
        gameOverState = new GameOverState(fsm);

        fsm.Init(placeShipAState);

        gameMode = GameModeManager.Instance.currentGameMode;
    }

    private void OnEnable()
    {
        inputActions.Enable();
    }

    private void OnDisable()
    {
        inputActions.Disable();
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        fsm.currentState.UpdateLogic();
    }

    public void FixedUpdate()
    {
        fsm.currentState.UpdatePhysics();
    }

    public void HandleCellClicked(GridManager gridManager, int x, int y)
    {
        fsm.currentState.HandleCellClicked(gridManager, x, y);
    }

    public void HandleCellPreview(GridManager gridManager, int x, int y)
    {
        if (fsm.currentState == gameOverState)
        {
            return;
        }

        fsm.currentState.HandleCellPreview(gridManager, x, y);
    }

    public void HandleCellExitPreview(GridManager gridManager, int x, int y)
    {
        if (fsm.currentState == gameOverState)
        {
            return;
        }

        fsm.currentState.HandleCellExitPreview(gridManager);
    }

    public void UsePowerUp(PowerUp powerUp)
    {
        fsm.currentState.UsePowerUp(powerUp);
    }
    
    public void PlaceShip(Ship ship)
    {
        fsm.currentState.PlaceShip(ship);
    }

    public void EndTurn()
    {
        if (currentPhase == TurnBasePhase.PlaceShipA)
        {
            if (!placeShipAState.isPlaceDone)
            {
                return;
            }

            fsm.ChangeState(placeShipBState);
            return;
        }

        if (currentPhase == TurnBasePhase.PlaceShipB)
        {
            if (!placeShipBState.isPlaceDone)
            {
                return;
            }

            if (gameMode == GameMode.Single)
            {
                return;
            }

            fsm.ChangeState(shottingAState);
            return;
        }

        if (currentPhase == TurnBasePhase.ShottingA)
        {
            fsm.ChangeState(shottingBState);
            return;
        }

        if (currentPhase == TurnBasePhase.ShottingB)
        {
            if (gameMode == GameMode.Single)
            {
                return;
            }

            fsm.ChangeState(shottingAState);
            return;
        }
    }

    public void GiveUp()
    {
        gameOverState.winner = playerCurrentName == PlayerName.A ? PlayerName.B : PlayerName.A;
        fsm.ChangeState(gameOverState);
    }

    private IEnumerator ApplyAILogicC()
    {
        yield return StartCoroutine(shottingBState.ApplyAILogicC());
    }
}
