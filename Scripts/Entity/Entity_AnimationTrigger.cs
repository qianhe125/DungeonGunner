using UnityEngine;

//进行动画触发的脚本
public class Entity_AnimationTrigger : MonoBehaviour
{
    private Entity entity { set; get; }
    private Entity_Combat entityCombat;
    private VFXAutoController autoController;

    protected virtual void Awake()
    {
        entity = GetComponentInParent<Entity>();
        entityCombat = GetComponentInParent<Entity_Combat>();
        autoController = GetComponentInParent<VFXAutoController>();
    }

    public virtual void AttackOver()
    {
        entity.CallAnimationTrigger();
    }

    public void AttackTrigger()
    {
        entityCombat.PerformAttack();
    }

    public void WaitForAnimatorDestroy()
    {
        if (autoController.waitTimeDestroy == false)
        {
            Destroy(autoController.gameObject);
        }
        else
        {
            Debug.Log("未设置?");
        }
    }
}