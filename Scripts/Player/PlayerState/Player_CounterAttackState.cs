using UnityEngine;

public class Player_CounterAttackState : PlayerState
{
    private Player_Combat combat;
    //是否有反击到敌人
    private bool counteredSomeone;
    public Player_CounterAttackState(Player player, StateMachine stateMachine, string animBoolName) : base(player, stateMachine, animBoolName)
    {
        combat=player.GetComponent<Player_Combat>();
    }

    public override void Enter()
    {
        Debug.Log("进入了CounterAttackState");
        base.Enter();
        stateTimer = combat.GetCounterRecovery();
        //只会执行一次检测,如果失败会出现僵直
        counteredSomeone = combat.CounterAttackPerform();
        anim.SetBool("counterAttackPerformed", counteredSomeone);
    }
    public override void Update()
    {
        base.Update();
        rg.linearVelocity = new Vector2(0, rg.linearVelocityY);
        if(stateTimer<0&&counteredSomeone==false)
        {
            stateMachine.ChangeState(player.idleState);
        }
        //执行成功,trigger退出
        if(triggerCalled)
        {
            stateMachine.ChangeState(player.idleState);
        }
    }
}
