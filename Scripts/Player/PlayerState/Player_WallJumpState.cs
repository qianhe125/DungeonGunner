using UnityEngine;

public class Player_WallJumpState : PlayerState
{
    public Player_WallJumpState(Player player, StateMachine stateMachine, string animBoolName) : base(player, stateMachine, animBoolName)
    {
    }

    public override void Enter()
    {
        base.Enter();
        player.SetVelocity(player.GetWallJumpSpeed().x * -player.faceDir, player.GetWallJumpSpeed().y);
    }

    public override void Update()
    {
        base.Update();
        if (input.Player.Attack.WasPressedThisFrame())//跳跃状态也可以下劈
        {
            stateMachine.ChangeState(player.jumpAttackState);
        }
        if (rg.linearVelocityY < 0)
        {
            stateMachine.ChangeState(player.fallState);
        }
        if (player.wallDetected)
        {
            stateMachine.ChangeState(player.wallSlideState);
        }
    }
}