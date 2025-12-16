using UnityEngine;

public class ShottingAState : State
{
    public ShottingAState(FSM fsm) : base(fsm)
    {
    }

    public override void Enter()
    {
        base.Enter();
        Debug.Log("Enter ShottingAState");

        GameManager.Instance.currentPhase = TurnBasePhase.ShottingA;
        GameManager.Instance.boardHolderA.gameObject.SetActive(false);
        GameManager.Instance.boardHolderB.gameObject.SetActive(true);
    }
}
