using NUnit.Framework;
using Sirenix.OdinInspector;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Player_Stats : Entity_Stats
{
    [ShowInInspector] private List<string> activeBuff = new();
    private Inventory_Player inventoryPlayer;

    public bool CanApplyBuff(string source)
    {
        inventoryPlayer ??= GetComponent<Inventory_Player>();
        return !activeBuff.Contains(source);
    }

    public void ApplyBuff(BuffEffectData[] buffToApply, string source)
    {
        foreach (BuffEffectData buff in buffToApply)
        {
            {
                ApplySingleBuff(buff, buff.duration, source);
            }
        }
    }

    public void ApplySingleBuff(BuffEffectData buffToApply, float duration, string source)
    {
        StartCoroutine(SingleBuffCo(buffToApply, duration, source));
    }

    private IEnumerator SingleBuffCo(BuffEffectData buffToApply, float duration, string source)
    {
        activeBuff.Add(source);
        GetStatsBtType(buffToApply.type).AddModifier(buffToApply.value, source);
        yield return new WaitForSeconds(duration);
        GetStatsBtType(buffToApply.type).RemoveModifier(source);
        inventoryPlayer.TriggerUpdateUI();//移除Buff时要更新面板
        activeBuff.Remove(source);
    }
}