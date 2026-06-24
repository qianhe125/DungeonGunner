using System;
using UnityEngine;

public class Player_DomainExpansionState : PlayerState
{
    private Vector2 originalPosition;
    private float originalGravity;
    private float finalRiseDistance;

    private bool isLevitating;//是否在悬浮
    private bool createdDomain;//是否创造领域

    private float riseSpeed;

    private float riseMaxDistance;

    public Player_DomainExpansionState(Player player, StateMachine stateMachine, string animBoolName) : base(player, stateMachine, animBoolName)
    {
    }

    public override void Enter()
    {
        base.Enter();
        riseMaxDistance = player.skillManager.domainExpansion.riseMaxDistance;
        riseSpeed = player.skillManager.domainExpansion.riseSpeed;
        originalPosition = player.transform.position;
        originalGravity = rg.gravityScale;
        finalRiseDistance = GetAvailableRiseDistance();

        player.SetVelocity(0, riseSpeed);
    }

    public override void Exit()
    {
        base.Exit();
        rg.gravityScale = originalGravity;
        isLevitating = false;
        createdDomain = false;
    }

    public override void Update()
    {
        base.Update();

        if (Vector2.Distance(originalPosition, player.transform.position) >= finalRiseDistance && isLevitating == false)
        {
            Levitate();
        }
        if (isLevitating)
        {
            skillManager.domainExpansion.DoSpellCasting();
            if (stateTimer <= 0)
            {
                stateMachine.ChangeState(player.idleState);
            }
        }
    }

    private void Levitate()
    {
        isLevitating = true;
        rg.linearVelocity = Vector2.zero;
        rg.gravityScale = 0;

        stateTimer = skillManager.domainExpansion.GetDomainDuration();
        if (createdDomain == false)
        {
            createdDomain = true;
            skillManager.domainExpansion.CreateDomain();
        }
    }

    private float GetAvailableRiseDistance()
    {
        RaycastHit2D hit = Physics2D.Raycast(player.transform.position, Vector2.up, riseMaxDistance, player.whatIsGround);
        return hit.collider != null ? hit.distance - 1 : riseMaxDistance;//减去人的一半身高
    }
}