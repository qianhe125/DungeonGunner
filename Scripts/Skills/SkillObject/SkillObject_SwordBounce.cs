using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class SkillObject_SwordBounce : SkillObject_Sword
{
     private float bounceSpeed = 15f;
    private float detectedDistance = 10f;
    private int bounceCount;

    private Collider2D[] enemyTargets;
    private Transform nextTarget;
    private List<Transform> selectBefore = new();

    protected override void OnTriggerEnter2D(Collider2D collision)
    {
        if (enemyTargets == null)
        {
            enemyTargets = GetEnemiesAround(transform, detectedDistance);
            SetRigidBodyEnable(false);
        }
        DamageEnemiesInRadius(transform, 0.8f);
        Debug.Log(bounceCount);
        if (enemyTargets.Length <= 1||bounceCount==0)
        {
            SwordShouldComeback();
        }
        else
        {
            nextTarget = GetNextTargetByCloset();
        }

    }

    protected override void Update()
    {
        HandleBounce();
        SwordComeBack();
    }
    public override void SetupSword(Skill_ThrowSword throwSword, Vector2 direction)
    {
        base.SetupSword(throwSword, direction);
        bounceSpeed=throwSword.bounceSpeed;
        detectedDistance= throwSword.detectedDistance;
        bounceCount= throwSword.bounceCount;
        anim.SetBool("Spin", true);
    }
    private void HandleBounce()
    {
        if (nextTarget == null)
            return;

        transform.position=Vector2.MoveTowards(transform.position,nextTarget.position, bounceSpeed*Time.deltaTime);
        if(Vector2.Distance(transform.position,nextTarget.position)<0.1f)
        {
            BounceToNextPlayer();
            DamageEnemiesInRadius(transform, 0.8f);
            if (bounceCount==0||nextTarget==null)
            {
                nextTarget = null;
                SwordShouldComeback();
            }
        }
    }

    private  void BounceToNextPlayer()
    {
        bounceCount--;
        nextTarget = GetNextTargetByCloset();
    }
    private Transform GetNextTargetByCloset()
    {
        List<Transform> validTargets = GetValidTargets();
        Transform nextTarget = null;
        float minDistance = Mathf.Infinity;
        foreach (Transform target in validTargets)
        {
            //不再走向自己
            if(target==this.nextTarget)
            {
                continue;
            }
            var distance = Vector3.Distance(transform.position, target.position);
            if (distance < minDistance)
            {
                minDistance = distance;
                nextTarget = target;
            }
        }
        selectBefore.Add(nextTarget);
        return nextTarget;
    }
    private Transform GetNextTargetByRandom()
    {
        List<Transform> validTargets = GetValidTargets();
        int randomIdx=Random.Range(0,validTargets.Count);

        Transform nextTarget = validTargets[randomIdx];
        selectBefore.Add(nextTarget);

        return nextTarget;
    }
    private List<Transform> GetValidTargets()
    {
        List<Transform> validTargets = new List<Transform>();
        List<Transform> aliveTargets = GetAliveTargets();
        foreach(var target in aliveTargets)
        {
            if(target!=null&&!selectBefore.Contains(target))
            {
                validTargets.Add(target);
            }
        }
        if (validTargets.Count == 0)
        {
            selectBefore.Clear();
            return aliveTargets;
        }
        return validTargets;
    }

    private List<Transform> GetAliveTargets()
    {
        List<Transform> aliveTargets=new List<Transform>();
        foreach(var  target in enemyTargets)
        {
            if(target!=null)
            {
                aliveTargets.Add(target.transform);
            }
        }
        return aliveTargets;
    }

   
}
