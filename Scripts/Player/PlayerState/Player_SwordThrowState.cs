using UnityEngine;

public class Player_SwordThrowState : PlayerState
{
    private Camera mainCamera;

    public Player_SwordThrowState(Player player, StateMachine stateMachine, string animBoolName) : base(player, stateMachine, animBoolName)
    {
        mainCamera = GameObject.FindAnyObjectByType<Camera>();
        if (mainCamera == null)
            Debug.Log("主摄像为空");
    }

    public override void Enter()
    {
        base.Enter();
        skillManager.throwShard.EnableDots(true);
    }

    public override void Update()
    {
        base.Update();

        Vector3 dirToMouse = DirToMouse();
        player.HandleFlip(dirToMouse.x);
        player.SetVelocity(0, rg.linearVelocityY);

        skillManager.throwShard.PredictionTrajectory(dirToMouse);
        if (input.Player.Attack.WasPerformedThisFrame())
        {
            skillManager.throwShard.EnableDots(false);
            skillManager.throwShard.ConfirmTrajectory(dirToMouse);
            anim.SetBool("swordThrowPerformed", true);
        }
        if (input.Player.ThrowAword.WasPressedThisFrame() || triggerCalled)
        {
            stateMachine.ChangeState(player.idleState);
        }
    }

    public override void Exit()
    {
        base.Exit();
        anim.SetBool("swordThrowPerformed", false);
        skillManager.throwShard.EnableDots(false);
    }

    private Vector2 DirToMouse()
    {
        Vector2 playPos = player.transform.position;
        Vector2 mousePos = mainCamera.ScreenToWorldPoint(player.mousePosition);

        Vector2 direction = mousePos - playPos;
        return direction.normalized;
    }
}