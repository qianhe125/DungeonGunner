using UnityEngine;

public class Player_AiredState : PlayerState
{
    public Player_AiredState(Player player, StateMachine stateMachine, string animBoolName) : base(player, stateMachine, animBoolName)
    {
    }

    public override void Update()
    {
        base.Update();
        //空中可以左右移动
        if (player.moveInput.x != 0 && player.wallDetected == false)
        {
            player.SetVelocity(player.moveInput.x * player.GetMoveSpeed() * player.inAirMultiplier, rg.linearVelocityY);
        }
        if (input.Player.Attack.WasPressedThisFrame())
        {
            stateMachine.ChangeState(player.jumpAttackState);
        }
    }
}