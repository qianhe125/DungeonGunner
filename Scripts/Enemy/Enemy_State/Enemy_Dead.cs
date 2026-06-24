using UnityEngine;

public class Enemy_Dead : EnemyState
{
    private Collider2D collider;

    public Enemy_Dead(Enemy enemy, StateMachine stateMachine, string animBoolName) : base(enemy, stateMachine, animBoolName)
    {
        collider = enemy.GetComponent<Collider2D>();
    }

    public override void Enter()
    {
        base.Enter();
        collider.enabled = false;
        rg.linearVelocity = new Vector2(rg.linearVelocityX, 15f);
        rg.gravityScale = 15f;
        stateMachine.SwitchOffStateMachine();
    }
}