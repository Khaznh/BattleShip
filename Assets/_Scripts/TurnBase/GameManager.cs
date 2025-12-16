using UnityEngine;

public class GameManager : Singleton<GameManager>
{
    public TurnBasePhase currentPhase = TurnBasePhase.PlaceShipA;

    public GameObject boardHolderA;
    public GameObject boardHolderB;

    public GridManager gridManagerA;
    public GridManager gridManagerB;

    public int shipSpawnMax = 5;

    public FSM fsm;

    public PlaceShipAState placeShipAState;
    public PlaceShipBState placeShipBState;
    public ShottingAState shottingAState;

    public PlayerInput inputActions;

    public override void Awake()
    {
        base.Awake();

        inputActions = new PlayerInput();
        fsm = new FSM();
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
    void Start()
    {
        placeShipAState = new PlaceShipAState(fsm);
        placeShipBState = new PlaceShipBState(fsm);
        shottingAState = new ShottingAState(fsm);

        fsm.Init(placeShipAState);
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
        if (fsm.currentState != placeShipAState && fsm.currentState != placeShipBState)
        {
            return;
        }

        fsm.currentState.HandleCellPreview(gridManager, x, y);
    }

    public void HandleCellExitPreview(GridManager gridManager, int x, int y)
    {
        if (fsm.currentState != placeShipAState && fsm.currentState != placeShipBState)
        {
            return;
        }

        fsm.currentState.HandleCellExitPreview(gridManager);
    }
}
