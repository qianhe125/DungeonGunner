using UnityEngine;

public class Player_DashState : PlayerState
{
    public float gravityScale;
    public float dashDir;

    public Player_DashState(Player player, StateMachine stateMachine, string animBoolName) : base(player, stateMachine, animBoolName)
    {
    }

    public override void Enter()
    {
        base.Enter();
        //释放技能
        skillManager.dash.OnStartEffect();
        //冲刺有残影
        player.vfx.ImageEchoEffect(player.dashDuration);

        HandDashDir();
        stateTimer = player.dashDuration;
        gravityScale = rg.gravityScale;
        //在冲刺阶段不受重力影响
        rg.gravityScale = 0;
        //冲刺时不受攻击
        player.health.SetCanTakeDamage(false);
    }

    public override void Update()
    {
        base.Update();
        CancelDashState();

        player.SetVelocity(player.dashSpeed * dashDir, 0);

        if (stateTimer < 0)
        {
            if (player.groundDetected)
            { stateMachine.ChangeState(player.idleState); }
            else
            {
                stateMachine.ChangeState(player.fallState);
            }
        }
    }

    public override void Exit()
    {
        base.Exit();
        //物体运动结束后冲刺速度停止
        player.SetVelocity(0, 0);
        rg.gravityScale = gravityScale;
        //释放技能
        skillManager.dash.OnEndEffect();
        player.health.SetCanTakeDamage(true);
    }

    private void HandDashDir()
    {
        if (player.moveInput.x != 0)
        {
            dashDir = (int)player.moveInput.x;
        }
        else
        {
            dashDir = player.faceDir;
        }
    }

    public void CancelDashState()
    {
        if (player.wallDetected)
        {
            if (player.groundDetected)
            { stateMachine.ChangeState(player.idleState); }
            else
            {
                stateMachine.ChangeState(player.fallState);
            }
        }
    }
}