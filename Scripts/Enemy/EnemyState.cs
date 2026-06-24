using UnityEngine;

public class EnemyState : EntityState
{
    protected Enemy enemy;

    public EnemyState(Enemy enemy,StateMachine stateMachine, string animBoolName) : base(stateMachine, animBoolName)
    {
        this.enemy=enemy;
        rg = enemy.rg;
        anim=enemy.anim;
        stats = enemy.stats;
    }
    public override void UpdateAnimationParameters()
    {
        base.UpdateAnimationParameters();
        anim.SetFloat("moveAnimatorMultiplier", enemy.moveAnimatorMultiplier);
        float battleAnimatorSpeed = enemy.battleMoveSpeed / enemy.moveSpeed;
        anim.SetFloat("battleAnimatorSpeed", battleAnimatorSpeed);
        anim.SetFloat("xVelocity", rg.linearVelocityX);
    }
}
