using Sirenix.OdinInspector;
using System;
using System.Collections;
using Unity.VisualScripting;
using UnityEngine;

public class Object_Buff : MonoBehaviour
{
    [Title("是否可以被获取")]
    [SerializeField] private bool canBeUsed = true;

    [Title("所有Buff效果")]
    [SerializeField] private BuffEffectData[] buffs;

    [Title("Buff的名称")]
    [SerializeField] private string buffName;

    [Title("上下浮动的速率")]
    [SerializeField] private float floatSpeed = 1f;

    [Title("上下浮动的程度")]
    [SerializeField] private float floatRange = 0.1f;

    [Title("跟随的速度")]
    [SerializeField] private float moveSpeed = 3f;

    private Vector3 startPosition;
    private SpriteRenderer spr;
    private Player_Stats modifier;

    private void Start()
    {
        startPosition = transform.position;
        spr = GetComponentInChildren<SpriteRenderer>();
    }

    private void Update()
    {
        if (canBeUsed)
        {
            float yOffset = Mathf.Sin(Time.time * floatSpeed) * floatRange;
            transform.position = startPosition + new Vector3(0, yOffset);
        }
    }

    private void OnTriggerEnter2D(Collider2D player)
    {
        if (!player.gameObject.CompareTag("Player"))
        {
            return;
        }
        if (canBeUsed == false)
        {
            return;
        }
        if (modifier == null)
        {
            modifier = player.GetComponent<Player_Stats>();
        }
        StartCoroutine(MoveToPlayerCenter(player.transform));
    }

    private IEnumerator MoveToPlayerCenter(Transform target)
    {
        canBeUsed = false;
        float distance = Vector3.Distance(transform.position, target.position);
        while (distance >= 0.5f)
        {
            Debug.Log("执行中.....");
            distance = Vector3.Distance(transform.position, target.position);
            transform.position = Vector3.Lerp(transform.position, target.position, Time.deltaTime * moveSpeed);
            yield return null;
        }
        if (modifier.CanApplyBuff(buffName))
        {
            modifier.ApplyBuff(buffs, buffName);
            Destroy(gameObject);
        }
    }
}