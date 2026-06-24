using UnityEngine;

public class Player_JumpAttackState : PlayerState
{
    public bool touchGround;
    public bool dropTrigger;

    public Player_JumpAttackState(Player player, StateMachine stateMachine, string animBoolName) : base(player, stateMachine, animBoolName)
    {
    }

    public override void Enter()
    {
        base.Enter();
        touchGround = false;
        //下落攻击会向下加速
        dropTrigger = true;
    }

    public override void Update()
    {
        base.Update();
        //设置触发器的目的是防止Enter()与Exit()变化太快,无法进入Update()
        if (dropTrigger)
        {
            dropTrigger = false;
            player.SetVelocity(player.GetWallJumpSpeed().x * player.faceDir, player.GetWallJumpSpeed().y);
        }
        //设置touchGround是只让触发器执行一次
        if (player.groundDetected && touchGround == false)
        {
            touchGround = true;
            anim.SetTrigger("jumpAttackTrigger");
            player.SetVelocity(0, rg.linearVelocityY);
        }

        if (triggerCalled && player.groundDetected)
        {
            stateMachine.ChangeState(player.idleState);
        }
    }
}