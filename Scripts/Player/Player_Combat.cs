using Sirenix.OdinInspector;
using UnityEngine;

public class Player_Combat:Entity_Combat
{
    [Title("反击的硬直时间")]
    [SerializeField] private float counterRecovery = .25f;

    public bool CounterAttackPerform()
    {
        bool performSuccessed=false;
        foreach(var target in GetDetectedCollider())
        {
            ICounterable counterable=target.GetComponent<ICounterable>();

            if(counterable == null )
            {
                continue;
            }
            //反击的时机正确
            if(counterable.CanbeCountered)
            {
                //敌人被反击
                counterable.HandleCounter();
                performSuccessed=true;
            }
        }
        return performSuccessed;
    }
    public float GetCounterRecovery()
    {
        return counterRecovery;
    }
}
