using UnityEngine;

public class Object_Chest : MonoBehaviour, IDamagable
{
    private Animator anim => GetComponentInChildren<Animator>();

    private Entity_VFX vfx => GetComponent<Entity_VFX>();

    private Rigidbody2D rg => GetComponent<Rigidbody2D>();

    [SerializeField] Vector2 knockback;

    public bool TakeDamage(float damage, float elementalDamage,ElementType element, Transform damageDealer)
    {
        vfx.PlayOnDamageVfx();
        anim.SetBool("openChest", true);
        rg.linearVelocity = knockback;
        rg.angularVelocity = Random.Range(-200f, 200f);
        return true;
    }
}
