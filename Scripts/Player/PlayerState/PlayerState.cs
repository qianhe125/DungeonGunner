using UnityEngine;

public abstract class PlayerState : EntityState
{
    protected Player player;
    protected PlayerInputSet input;
    protected Player_SkillManager skillManager;

    public PlayerState(Player player, StateMachine stateMachine, string animBoolName) : base(stateMachine, animBoolName)
    {
        this.player = player;
        this.anim = player.anim;
        this.rg = player.rg;
        this.input = player.playerInput;
        this.skillManager = player.skillManager;
        stats = player.stats;
    }

    public override void Update()
    {
        base.Update();
        if (input.Player.Dash.WasPressedThisFrame() && CanDash())
        {
            skillManager.dash.SetSkillOnCooldown();
            stateMachine.ChangeState(player.dashState);
        }
        if (input.Player.UltimateSpell.WasCompletedThisFrame() && skillManager.domainExpansion.CanUseThisSkill())
        {
            if (skillManager.domainExpansion.InstantDomain())
            {
                skillManager.domainExpansion.CreateDomain();
            }
            else
            {
                stateMachine.ChangeState(player.domainExpansionState);
            }
            skillManager.domainExpansion.SetSkillOnCooldown();
        }
    }

    public override void UpdateAnimationParameters()
    {
        base.UpdateAnimationParameters();
        anim.SetFloat("yVelocity", rg.linearVelocityY);
    }

    public bool CanDash()
    {
        if (skillManager.dash.CanUseThisSkill() == false)
        {
            return false;
        }

        if (player.wallDetected)
        {
            return false;
        }
        if (stateMachine.currentState == player.dashState
            || stateMachine.currentState == player.domainExpansionState
            || stateMachine.currentState == player.swordComeback)
        {
            return false;
        }

        return true;
    }
}