using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class StateBase
{

    protected EnemyBase enemy;
    public StateBase(EnemyBase enemy)
    {
        this.enemy = enemy;
    }
    public abstract void Enter();
    public abstract void Execute();
    public abstract void PhysicsExecute();
    public abstract void Exit();

}
