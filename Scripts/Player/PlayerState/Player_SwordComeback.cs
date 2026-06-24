using UnityEngine;

public class Player_SwordComeback : PlayerState
{
    private float moveDamp = 0.5f;

    public Player_SwordComeback(Player player, StateMachine stateMachine, string animBoolName) : base(player, stateMachine, animBoolName)
    {
    }

    public override void Enter()
    {
        base.Enter();
        player.SetVelocity(0, rg.linearVelocityY);

        skillManager.throwShard.SwordCanComeback();
        skillManager.throwShard.SetSwordLayer();
    }

    public override void Update()
    {
        base.Update();
        player.SetVelocity(player.moveInput.x * player.GetMoveSpeed() * moveDamp, rg.linearVelocityY);
        if (skillManager.throwShard.SwordIsEmpty())
        {
            stateMachine.ChangeState(player.idleState);
        }
    }
}