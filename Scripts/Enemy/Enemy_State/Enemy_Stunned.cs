using UnityEngine;

public class Enemy_Stunned : EnemyState
{
    public Enemy_Stunned(Enemy enemy, StateMachine stateMachine, string animBoolName) : base(enemy, stateMachine, animBoolName)
    {

    }
    public override void Enter()
    {
        base.Enter();
        stateTimer = enemy.stunnedDuration;
        rg.linearVelocity = new Vector2(enemy.stunnedVelocity.x * -enemy.faceDir, enemy.stunnedVelocity.y);
    }
    public override void Update()
    {
        base.Update();
        if (stateTimer<0)
        {
            stateMachine.ChangeState(enemy.idleState);
        }
    }
}
