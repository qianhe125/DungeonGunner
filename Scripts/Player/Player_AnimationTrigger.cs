using UnityEngine;

public class Player_AnimationTrigger : Entity_AnimationTrigger
{
    private Player player;

    protected override void Awake()
    {
        base.Awake();
        player=GetComponentInParent<Player>();
    }
    private void ThrowSword() => player.skillManager.throwShard.ThrowShard();
}
