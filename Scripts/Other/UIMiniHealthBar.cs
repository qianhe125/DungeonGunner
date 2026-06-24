using System;
using UnityEngine;

public class UIMiniHealthBar : MonoBehaviour
{
    private Entity entity;

    private void Awake()
    {
        entity=GetComponentInParent<Entity>();
    }
    private void OnEnable()
    {
        entity.OnFlipped += FlipHealBar;
    }
    private void OnDisable()
    {
        entity.OnFlipped-= FlipHealBar;
    }

    private void FlipHealBar()
    {
        transform.rotation= Quaternion.identity;
    }
}
