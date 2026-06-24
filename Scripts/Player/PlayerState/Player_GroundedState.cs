using UnityEngine;

public class Player_GroundedState : PlayerState
{
    public Player_GroundedState(Player player, StateMachine stateMachine, string animBoolName) : base(player, stateMachine, animBoolName)
    {
    }
    public override void Update()
    {
        base.Update();

        if(input.Player.Jump.WasPressedThisFrame())
        {
            stateMachine.ChangeState(player.jumpState);
        }
        if (input.Player.Attack.WasPressedThisFrame())
        {
            stateMachine.ChangeState(player.attackState);
        }
        if(input.Player.CounterAttack.WasPressedThisFrame())
        {
            stateMachine.ChangeState(player.counterAttackState);
        }
        if(input.Player.ThrowAword.WasPressedThisFrame()&&skillManager.throwShard.CanUseThisSkill())
        {
           stateMachine.ChangeState(player.swordThrowState);
        }
        if(input.Player.ThrowAword.WasPressedThisFrame() && skillManager.throwShard.canComeback)
        {
            stateMachine.ChangeState(player.swordComeback);
        }
        if (skillManager.throwShard.outOfMixDistance && skillManager.throwShard.canComeback)
        {
            stateMachine.ChangeState(player.swordComeback);
        }
        //从高处侧滑向地面

        if (rg.linearVelocityY < 0&&player.groundDetected==false)//防止转换太快,进入 fallState
        {
            stateMachine.ChangeState(player.fallState);
        }
    }
}
