using UnityEngine;

public class Enemy_Skeleton : Enemy, ICounterable
{
    public bool CanbeCountered => canBeStunned;

    protected override void Awake()
    {
        base.Awake();
        idleState = new Enemy_Idle(this, stateMachine, "idle");
        moveState = new Enemy_Move(this, stateMachine, "move");
        attackState = new Enemy_Attack(this, stateMachine, "attack");
        battleState = new Enemy_BattleState(this, stateMachine, "battleAttack");
        deadState = new Enemy_Dead(this, stateMachine, "idle");
        stunnedState = new Enemy_Stunned(this, stateMachine, "stunned");
    }
    protected override void Update()
    {
        base.Update();
    }
    protected override void Start()
    {
        base.Start();
        stateMachine.Initialize(idleState);
    }
    public void HandleCounter()
    {
        if (CanbeCountered == false)
            return;
        stateMachine.ChangeState(stunnedState);
    }
}
