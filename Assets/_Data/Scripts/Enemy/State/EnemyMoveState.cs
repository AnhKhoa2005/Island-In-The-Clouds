using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyMoveState : StateBase
{
    public EnemyMoveState(EnemyBase enemy) : base(enemy)
    {
    }

    public override void Enter()
    {
        enemy.Anim.CrossFade("Run", 0.1f);

        if (enemy.Agent == null || enemy.Target == null)
            return;
        enemy.Agent.SetDestination(enemy.Target.position);
    }

    public override void Execute()
    {
        Move();
    }

    public override void Exit()
    {

    }

    public override void PhysicsExecute()
    {

    }

    private void Move()
    {
        if (enemy.Agent == null || enemy.Target == null)
            return;

        // Lấy hướng từ NavMeshAgent (đã tính toán đường đi)
        Vector3 dir = enemy.Agent.desiredVelocity;

        if (dir.magnitude > 0.1f)
            dir = dir.normalized; // Normalize để có tốc độ đều
        else
            return; // Không di chuyển nếu đã đến đích


        // Di chuyển với tốc độ CỐ ĐỊNH
        enemy.transform.position += dir * enemy.MoveSpeed * Time.deltaTime;

        // Đồng bộ lại với NavMeshAgent để nó biết vị trí hiện tại
        enemy.Agent.nextPosition = enemy.transform.position;

        // Xoay mượt bằng Slerp
        Quaternion targetRotation = Quaternion.LookRotation(dir);
        float rotationSpeed = 10f; // Tốc độ xoay, càng lớn càng nhanh
        enemy.transform.rotation = Quaternion.Slerp(
            enemy.transform.rotation,
            targetRotation,
            rotationSpeed * Time.deltaTime
        );
    }
}
