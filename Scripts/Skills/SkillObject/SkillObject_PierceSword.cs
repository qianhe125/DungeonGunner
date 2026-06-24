using UnityEngine;

public class SkillObject_PierceSword : SkillObject_Sword
{
    private int pierceAmount;
    public override void SetupSword(Skill_ThrowSword throwSword, Vector2 direction)
    {
        base.SetupSword(throwSword, direction);
        pierceAmount=throwSword.pierceAmount;
    }

    protected override void OnTriggerEnter2D(Collider2D collision)
    {
        bool hitGround = collision.gameObject.layer == LayerMask.NameToLayer("Ground");

        if (hitGround||pierceAmount<=0)
        {
            //一旦检测到地面或者穿透次数已用尽,销毁
            DamageEnemiesInRadius(transform,0.3f);
            StopSword(collision);
            return;
        }
        pierceAmount--;
        DamageEnemiesInRadius(transform, 0.3f);
    }
}
