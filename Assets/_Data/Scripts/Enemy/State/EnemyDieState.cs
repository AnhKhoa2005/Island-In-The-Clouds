using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyDieState : StateBase
{
    public EnemyDieState(EnemyBase enemy) : base(enemy)
    {
    }

    public override void Enter()
    {
        enemy.Anim.CrossFade("Die", 0.1f);
        enemy.Agent.isStopped = true;
        enemy.Agent.ResetPath();
        enemy.tag = "Untagged";
        enemy.DestroyEnemy();

    }

    public override void Execute()
    {

    }

    public override void Exit()
    {

    }

    public override void PhysicsExecute()
    {

    }


}
