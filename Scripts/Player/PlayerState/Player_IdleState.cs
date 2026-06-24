using UnityEngine;

public class Player_IdleState : Player_GroundedState
{
    public Player_IdleState(Player player, StateMachine stateMachine, string stateName) : base(player, stateMachine, stateName)
    {
    }
    public override void Enter()
    {
        base.Enter();
        //进入Idle状态之前将速度置为0,防止空中跳跃出现滑行
        player.SetVelocity(0,rg.linearVelocityY);
    }
    public override void Update()
    {
        base.Update();
        if (player.moveInput.x == player.faceDir && player.wallDetected)
            return;

        if(player.moveInput.x!=0)
        {
            stateMachine.ChangeState(player.moveState);
        }
    }
}
