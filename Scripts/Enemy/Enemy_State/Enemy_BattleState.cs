using UnityEngine;

public class Enemy_BattleState : EnemyState
{
    private Transform playerPos;
    private Transform lastTarget;

    public Enemy_BattleState(Enemy enemy, StateMachine stateMachine, string animBoolName) : base(enemy, stateMachine, animBoolName)
    {
    }

    public override void Enter()
    {
        base.Enter();
        UpdateBattleTime();
        if (playerPos == null)
        {
            playerPos = enemy.GetPlayerReference();
        }
        if (ShouldRetreatDistance())
        {
            rg.linearVelocity = new Vector2(enemy.retreatDir.x * -DirectionFaceToPlayer(), enemy.retreatDir.y);
            enemy.HandleFlip(DirectionFaceToPlayer());
        }
    }

    public override void Update()
    {
        base.Update();
        if (enemy.PlayerDetected())
        {
            UpdateTargetIfNeeded();
            UpdateBattleTime();
        }
        if (BattleTimeIsOver())
        {
            stateMachine.ChangeState(enemy.idleState);
        }
        if (WithinAttackRange() && enemy.PlayerDetected())//确认玩家是在这个范围并且有被检测到
        {
            stateMachine.ChangeState(enemy.attackState);
        }
        else//移动到玩家身边
        {
            enemy.SetVelocity(enemy.GetBattleMoveSpeed() * DirectionFaceToPlayer(), rg.linearVelocityY);
        }
    }

    private void UpdateTargetIfNeeded()
    {
        if (enemy.PlayerDetected() == false)
        { return; }
        Transform newTarget = enemy.PlayerDetected().transform;
        if (lastTarget != newTarget)
        {
            lastTarget = newTarget;
            playerPos = newTarget;
        }
    }

    public void UpdateBattleTime() => enemy.lastTimeWasInBattle = Time.time;

    public bool BattleTimeIsOver() => enemy.lastTimeWasInBattle + enemy.battleTimeDuration < Time.time;

    public bool ShouldRetreatDistance() => enemy.minRetreatDistance > DistanceToPlayer();

    public bool WithinAttackRange() => enemy.attackDistance > DistanceToPlayer();

    public float DistanceToPlayer()
    {
        if (playerPos == null)
            return float.MaxValue;
        return Mathf.Abs(playerPos.position.x - enemy.transform.position.x);
    }

    public int DirectionFaceToPlayer()
    {
        if (playerPos == null) return 1;
        return playerPos.position.x > enemy.transform.position.x ? 1 : -1;
    }
}