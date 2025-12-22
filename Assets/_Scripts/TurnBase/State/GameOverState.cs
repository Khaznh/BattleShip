using UnityEngine;

public class GameOverState : State
{
    public GameOverState(FSM fsm) : base(fsm)
    {
    }

    public override void Enter()
    {
        base.Enter();

        Debug.Log("DumaWin roi");

        GameManager.Instance.currentPhase = TurnBasePhase.GameOver;

        GameManager.Instance.boardHolderA.gameObject.SetActive(false);
        GameManager.Instance.boardHolderB.gameObject.SetActive(false);
    }
}
