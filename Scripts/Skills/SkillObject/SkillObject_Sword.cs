using Unity.VisualScripting;
using UnityEngine;

public class SkillObject_Sword : SkillObject_Base
{
    protected Skill_ThrowSword throwSword;

    protected Transform swordHolderPos;
    protected bool shouldComeback;
    protected float comebackMoveDistance;
    protected float maxDistanceAllowed;

    protected virtual void Update()
    {
        transform.right = rg.linearVelocity;
        SwordComeBack();
    }

    public void SwordShouldComeback() => shouldComeback = true;

    public void SetRigidBodyEnable(bool enable)
    {
        rg.simulated = enable;
        rg.gravityScale = enable ? 0 : 3.5f;
    }

    public void SetSpriteLayer()
    {
        if (spr == null)
        {
            Debug.Log("spr为空");
        }
        spr.sortingLayerName = ("Player");
    }

    public void SwordComeBack()
    {
        float distance = Vector3.Distance(transform.position, swordHolderPos.position);
        if (distance > maxDistanceAllowed)
        {
            throwSword.OutOfMixDistance(true);
            throwSword.SetEnableComeback(true);
            shouldComeback = true;
            if (throwSword.comebackHasDamage)
            {
                SetRigidBodyEnable(false);
            }
        }

        if (shouldComeback == false)
            return;
        if (throwSword.comebackHasDamage && rg.simulated == false)
        {
            SetRigidBodyEnable(true);
        }
        transform.parent = null;
        transform.rotation = Quaternion.Lerp(transform.rotation, Quaternion.Euler(0, 0, 90), Time.deltaTime * comebackMoveDistance * 30);
        transform.position = Vector3.MoveTowards(transform.position, swordHolderPos.position, comebackMoveDistance);
        if (distance < 0.15f)
        {
            shouldComeback = false;
            throwSword.SetEnableComeback(false);
            throwSword.OutOfMixDistance(false);
            Destroy(gameObject);
        }
    }

    public virtual void SetupSword(Skill_ThrowSword throwSword, Vector2 direction)
    {
        this.throwSword = throwSword;

        rg.linearVelocity = direction;
        comebackMoveDistance = throwSword.comebackMoveDistance;
        maxDistanceAllowed = throwSword.maxDistanceAllowed;
        playerStats = throwSword.player.stats;
        damageScaleData = throwSword.damageScale;
        this.swordHolderPos = throwSword.swordHolderPos;
    }

    protected virtual void OnTriggerEnter2D(Collider2D collision)
    {
        StopSword(collision);
        DamageEnemiesInRadius(transform, 1f);
    }

    protected virtual void StopSword(Collider2D collision)
    {
        HandleSwordTopDownFlip(collision);
        SetRigidBodyEnable(false);
        transform.parent = collision.transform;
    }

    public void HandleSwordTopDownFlip(Collider2D collision)
    {
        int layMask = 1 << LayerMask.NameToLayer("Ground");
        bool hitGround = collision.gameObject.layer == LayerMask.NameToLayer("Ground");
        if (hitGround)
        {
            Vector2 position = transform.position;
            float distance = 1f;
            var existUp = Physics2D.OverlapCircle(position + Vector2.up * distance, 0.01f, layMask);
            var existDown = Physics2D.OverlapCircle(position + Vector2.down * distance, 0.01f, layMask);
            var existLeft = Physics2D.OverlapCircle(position + Vector2.left * distance, 0.01f, layMask);
            var existRight = Physics2D.OverlapCircle(position + Vector2.right * distance, 0.01f, layMask);
            if (existDown == false && ((existLeft == false && existRight == false) || (existLeft && existRight)))
            {
                transform.rotation = Quaternion.Euler(0, 0, 90);
            }
            else if (existUp == false && ((existLeft == false && existRight == false) || (existLeft && existRight)))
            {
                transform.rotation = Quaternion.Euler(0, 0, -90);
            }
            else if (existLeft == false && ((existUp == false && existDown == false) || (existUp && existDown)))
            {
                transform.rotation = Quaternion.Euler(0, 0, 0);
            }
            else if (existRight == false && ((existUp == false && existDown == false) || (existUp && existDown)))
            {
                transform.rotation = Quaternion.Euler(0, 0, 180);
            }
        }
    }

    private void OnDrawGizmos()
    {
        Gizmos.DrawWireSphere(transform.position + new Vector3(0, 1f, 0), 0.01f);
    }
}