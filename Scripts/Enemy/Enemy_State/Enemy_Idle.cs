using UnityEngine;

public class Enemy_Idle : Enemy_GroundState
{
    public Enemy_Idle(Enemy enemy, StateMachine stateMachine, string animBoolName) : base(enemy, stateMachine, animBoolName)
    {

    }
    public override void Enter()
    {
        base.Enter();
        enemy.SetVelocity(0, 0);
        stateTimer = enemy.idleTime;
    }
    public override void Update()
    {
        base.Update();
        if(rg.linearVelocityX!=0)
        {
            enemy.SetVelocity(0,0);
        }
        if(stateTimer<0)
        {
            stateMachine.ChangeState(enemy.moveState);
        }
    }
}
