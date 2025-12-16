using UnityEngine;

public class FSM
{
    public State currentState;

    public FSM() { }

    public void Init(State startingState)
    {
        currentState = startingState;
        currentState.Enter();
    }

    public void ChangeState(State newState)
    {
        currentState.Exit();
        currentState = newState;
        currentState.Enter();
    }
}
