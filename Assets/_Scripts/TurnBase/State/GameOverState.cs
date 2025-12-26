using UnityEngine;

public class GameOverState : State
{
    public PlayerName winner;

    public GameOverState(FSM fsm) : base(fsm)
    {
    }

    public override void Enter()
    {
        base.Enter();

        Debug.Log($"{winner} roi");

        GameManager.Instance.currentPhase = TurnBasePhase.GameOver;

        GameManager.Instance.boardHolderA.gameObject.SetActive(false);
        GameManager.Instance.boardHolderB.gameObject.SetActive(false);

        GameManager.Instance.rightPanel.GetComponent<InventoryMoveUI>().MoveToOriginalPosition();
        GameManager.Instance.leftPanel.GetComponent<InventoryMoveUI>().MoveToOriginalPosition();
    }
}
