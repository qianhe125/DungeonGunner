using UnityEngine;

public class EntityState
{
    public StateMachine stateMachine;
    public string animBoolName;

    protected Animator anim;
    protected Rigidbody2D rg;
    protected bool triggerCalled;
    protected float stateTimer;
    protected Entity_Stats stats;

    public EntityState(StateMachine stateMachine, string animBoolName)
    {
        this.stateMachine = stateMachine;
        this.animBoolName = animBoolName;
    }

    public virtual void UpdateAnimationParameters()
    {
    }

    public virtual void SyncAttackSpeed()
    {
    }

    public virtual void Enter()
    {
        Debug.Log("已进入" + animBoolName);
        anim.SetBool(animBoolName, true);
        triggerCalled = false;
    }

    public virtual void Exit()
    {
        anim.SetBool(animBoolName, false);
    }

    public virtual void Update()
    {
        stateTimer -= Time.deltaTime;
        UpdateAnimationParameters();
    }

    public void CallAnimationTrigger()
    {
        triggerCalled = true;
    }
}