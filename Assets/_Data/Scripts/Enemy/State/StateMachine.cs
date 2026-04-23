using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StateMachine : LoadComponents
{
    StateBase currentState;

    protected virtual void Update()
    {
        currentState?.Execute();
    }

    protected virtual void FixedUpdate()
    {
        currentState?.PhysicsExecute();
    }

    public void ChangeState(StateBase newState)
    {
        currentState?.Exit();
        currentState = newState;
        currentState.Enter();
    }

    protected override void LoadComponent()
    {

    }

    protected override void LoadComponentRuntime()
    {

    }
}
