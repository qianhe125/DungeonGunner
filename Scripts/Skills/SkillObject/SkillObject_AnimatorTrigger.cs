using UnityEngine;

public class SkillObject_AnimatorTrigger : MonoBehaviour
{
   private SkillObject_TimeEcho timeEcho;

    private void Awake()
    {
        timeEcho=GetComponentInParent<SkillObject_TimeEcho>();
    }
    private void PerformAttack()
    {
        timeEcho.PerformAttack();
    }
    private void TryTerminate(int attackCount)
    {
        if (attackCount == timeEcho.maxAttackCount)
        {
            timeEcho.HandleDeath();
        }
    }
}
