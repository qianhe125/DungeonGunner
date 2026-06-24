using UnityEngine;

public class Enemy_AnimationTrigger : Entity_AnimationTrigger
{
    private Enemy enemy;
    private Enemy_VFX enemy_VFX;

    protected override void Awake()
    {
        base.Awake();
        enemy=GetComponentInParent<Enemy>();
        enemy_VFX= GetComponentInParent<Enemy_VFX>();
        enemy_VFX.EnableAttackAlert(false);
    }
    public void EnableCounterWindow()
    {
        enemy.EnabledCounterWindow(true);
        enemy_VFX.EnableAttackAlert(true);
    }
    public void DisableCounterWindow()
    {
        enemy.EnabledCounterWindow(false);
        enemy_VFX.EnableAttackAlert(false);
    }
}
