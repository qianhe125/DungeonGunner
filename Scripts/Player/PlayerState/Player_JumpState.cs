using UnityEngine;

public class Player_JumpState : Player_AiredState
{
    public Player_JumpState(Player player, StateMachine stateMachine, string animBoolName) : base(player, stateMachine, animBoolName)
    {
    }

    public override void Enter()
    {
        base.Enter();
        rg.AddForce(Vector2.up * player.GetJumpSpeed(), ForceMode2D.Impulse);
    }

    public override void Update()
    {
        base.Update();
        if (rg.linearVelocityY < 0 && stateMachine.currentState != player.jumpAttackState)//如果是在跳跃攻击状态则不会触发下落
        {
            stateMachine.ChangeState(player.fallState);
        }
    }
}