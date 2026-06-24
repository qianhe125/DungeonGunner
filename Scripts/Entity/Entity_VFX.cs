using Sirenix.OdinInspector;
using System.Collections;
using UnityEngine;

public class Entity_VFX : MonoBehaviour
{
    public SpriteRenderer spr { get; private set; }
    private Material originalMaterial;
    private Entity entity;

    [SerializeField] private Material onDamageMaterial;

    [Title("受伤效果持续的时间")]
    [SerializeField] private float onDamageVfxDuration = .2f;

    [Title("攻击效果预制体"), Required]
    [SerializeField] private GameObject hitVFX;

    [SerializeField] private GameObject hitCritVFX;

    [SerializeField] private GameObject lightningStrikeVfx;

    [Title("攻击效果的颜色")]
    [SerializeField] private Color hitVfxColor = Color.white;

    [SerializeField] private Color chillVfxColor = Color.cyan;
    [SerializeField] private Color burnedColor = Color.red;
    [SerializeField] private Color shockColor = Color.yellow;

    private Color originalColor;
    private Coroutine onDamageVfxCoroutine;

    private void Awake()
    {
        spr = GetComponentInChildren<SpriteRenderer>();
        entity = GetComponent<Entity>();
        originalMaterial = spr.material;
        originalColor = Color.white;
    }

    public void PlayOnStatus(float duration, ElementType element)
    {
        if (element == ElementType.Ice)
        {
            StartCoroutine(PlayStatusVfxCo(duration, chillVfxColor));
        }
        else if (element == ElementType.Fire)
        {
            StartCoroutine(PlayStatusVfxCo(duration, burnedColor));
        }
        else if (element == ElementType.Lightning)
        {
            StartCoroutine(PlayStatusVfxCo(duration, shockColor));
        }
    }

    public void StopAllCoroutine()
    {
        StopAllCoroutines();
        spr.color = originalColor;
        spr.material = originalMaterial;
    }

    private IEnumerator PlayStatusVfxCo(float duration, Color effectColor)
    {
        float timeInterval = .25f;
        float timeHasPass = 0;

        Color lightColor = effectColor * 1.2f;
        Color darkColor = effectColor * 0.8f;
        bool toggle = true;
        while (timeHasPass < duration)
        {
            spr.color = toggle ? lightColor : darkColor;
            toggle = !toggle;

            yield return new WaitForSeconds(timeInterval);
            timeHasPass += timeInterval;
        }
        spr.color = Color.white;
    }

    public Color GetElementColor(ElementType element)
    {
        return element switch
        {
            ElementType.None => originalColor,
            ElementType.Fire => burnedColor,
            ElementType.Ice => chillVfxColor,
            ElementType.Lightning => shockColor,
            _ => originalColor,
        };
    }

    public void CreateLightningStrikeVFX()
    {
        Instantiate(lightningStrikeVfx, transform.position, Quaternion.identity, transform);
    }

    public void CreateOnHitVFX(Transform target, bool isCrit)
    {
        GameObject hitPrefab = isCrit ? hitCritVFX : hitVFX;
        GameObject vfx_obj = Instantiate(hitPrefab, target.position, Quaternion.identity, target);
        //跟随实体左右移动
        if (entity.faceRight == false && isCrit)
        {
            vfx_obj.transform.Rotate(0, 180, 0);
        }
        ////基础攻击不上色
        //if (element != ElementType.None)
        //{
        //    vfx_obj.GetComponentInChildren<SpriteRenderer>().color=GetElementColor(element);
        //}
    }

    public void PlayOnDamageVfx()
    {
        if (onDamageVfxCoroutine != null)
        {
            StopCoroutine(onDamageVfxCoroutine);
        }
        onDamageVfxCoroutine = StartCoroutine(OnDamageVfxCoroutine());
    }

    private IEnumerator OnDamageVfxCoroutine()
    {
        spr.material = onDamageMaterial;
        yield return new WaitForSeconds(onDamageVfxDuration);
        spr.material = originalMaterial;
    }
}