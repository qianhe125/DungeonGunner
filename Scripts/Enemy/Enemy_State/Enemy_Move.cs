using UnityEngine;

public class Enemy_Move : Enemy_GroundState
{
    public Enemy_Move(Enemy enemy, StateMachine stateMachine, string animBoolName) : base(enemy, stateMachine, animBoolName)
    {
    }

    public override void Enter()
    {
        base.Enter();
        //发呆结束,转身
        if (enemy.groundDetected == false || enemy.wallDetected)
        {
            enemy.Flip();
            anim.SetFloat("moveAnimatorMultiplier", enemy.moveAnimatorMultiplier);
        }
    }

    public override void Update()
    {
        base.Update();
        enemy.SetVelocity(enemy.GetMoveSpeed() * enemy.faceDir, rg.linearVelocityY);
        //进入站立状态,会发呆
        if (enemy.groundDetected == false || enemy.wallDetected)
        {
            stateMachine.ChangeState(enemy.idleState);
            enemy.SetVelocity(0, rg.linearVelocityY);
        }
    }
}