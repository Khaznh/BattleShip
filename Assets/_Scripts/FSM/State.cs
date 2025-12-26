using System;
using UnityEngine;

public class State
{
    private float timer;

    public State(FSM fsm)
    {

    }

    public virtual void Enter()
    {
        timer = Time.time;
    }
    public virtual void Exit() { }
    public virtual void UpdateLogic() { }
    public virtual void UpdatePhysics() { }

    public float TimeInState()
    {
        return Time.time - timer;
    }

    public virtual void HandleCellClicked(GridManager gridManager, int x, int y) { }
    public virtual void HandleCellPreview(GridManager gridManager, int x, int y) { }
    public virtual void HandleCellExitPreview(GridManager gridManager) { }
    public virtual void UsePowerUp(PowerUp powerUp) { }
    public virtual void PlaceShip(Ship ship) { }
}
