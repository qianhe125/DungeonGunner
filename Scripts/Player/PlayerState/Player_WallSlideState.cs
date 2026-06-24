using UnityEngine;

public class Player_WallSlideState : PlayerState
{
    public Player_WallSlideState(Player player, StateMachine stateMachine, string animBoolName) : base(player, stateMachine, animBoolName)
    {

    }
    public override void Update()
    {
        base.Update();
        HandWallSlide();
        if (input.Player.Jump.WasPressedThisFrame())
        {
            stateMachine.ChangeState(player.wallJumpState);
        }
        
        if (player.wallDetected == false)
        {
            stateMachine.ChangeState(player.fallState);
        }

        if(player.groundDetected)
        {
            stateMachine.ChangeState(player.idleState);
            //是否对角色撞墙时进行转向
            if(player.faceDir!=player.moveInput.x)
            { player.Flip(); }
        }
    }
    public void HandWallSlide()
    {
        if(player.wallDetected)
        {
            if(rg.linearVelocityY>0)
            {
                player.SetVelocity(player.moveInput.x, rg.linearVelocityY);
            }
            else
            {
            player.SetVelocity(player.moveInput.x,rg.linearVelocityY*player.wallSlideMultiplier);
            }
        }
    }
}
