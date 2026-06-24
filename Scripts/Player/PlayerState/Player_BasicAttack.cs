using UnityEngine;

public class Player_BasicAttack : PlayerState
{
    private float attackVelocityTimer;
    private float lastTimeAttack;
    private bool comboAttack = false;
    private int attackDir;

    private const int FirstComboIndex = 1;
    private int comboIndex = 1;
    private int comboLimit = 3;

    public Player_BasicAttack(Player player, StateMachine stateMachine, string animBoolName) : base(player, stateMachine, animBoolName)
    {
        if (comboLimit != player.GetAttackVelocityArray().Count)
        {
            Debug.LogWarning("调整了连击的上限");
            comboLimit = player.GetAttackVelocityArray().Count;
        }
    }

    public override void Enter()
    {
        base.Enter();
        comboAttack = false;
        AttackIndexReset();
        ControlAttackDir();
        //设置攻击段数
        anim.SetInteger("basicAttackIdx", comboIndex);
        //SyncAttackSpeed();
        GenerateAttackVelocity();
    }

    public override void Update()
    {
        base.Update();
        HandleAttackVelocity();

        if (input.Player.Attack.WasPressedThisFrame())
        {
            DelayNextAttack();
        }
        HandleExitState();
    }

    private void HandleExitState()
    {
        if (triggerCalled)
        {
            if (comboAttack)
            {
                //由于状态机在同一帧进行动画的进入与退出,animator会出现卡死
                //stateMachine.ChangeState(player.attackState);
                anim.SetBool(animBoolName, false);
                player.EnterAttackStateWithDelay();
            }
            else
            {
                stateMachine.ChangeState(player.idleState);
            }
        }
    }

    public override void Exit()
    {
        //攻击段数增加
        comboIndex = comboIndex % comboLimit + 1;
        //记录上一次攻击的时间
        lastTimeAttack = Time.time;
        base.Exit();
    }

    private void ControlAttackDir()
    {
        if (player.moveInput.x != 0)
        {
            attackDir = (int)player.moveInput.x;
        }
        else
        {
            attackDir = player.faceDir;
        }
    }

    private void HandleAttackVelocity()
    {
        attackVelocityTimer -= Time.deltaTime;
        //攻击后速度停止
        if (attackVelocityTimer < 0)
        {
            player.SetVelocity(0, rg.linearVelocityY);
        }
    }

    //连续按攻击键会有停顿
    private void DelayNextAttack()
    {
        if (comboIndex < comboLimit)
        {
            comboAttack = true;
        }
    }

    private void AttackIndexReset()
    {
        if (Time.time > lastTimeAttack + player.attackResetTime)
        {
            comboIndex = 1;
        }
    }

    private void GenerateAttackVelocity()
    {
        var attackVelocity = player.GetAttackVelocityArray()[comboIndex - 1];
        attackVelocityTimer = player.attackVelocityDuration;
        player.SetVelocity(attackVelocity.x * attackDir, attackVelocity.y);
    }
}