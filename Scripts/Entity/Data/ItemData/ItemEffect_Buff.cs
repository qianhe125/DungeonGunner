using System;
using UnityEngine;

[CreateAssetMenu(menuName = "RPG Setup/Item Data/Item Effect/BuffEffect", fileName = "Item Effect - Buff - ")]
public class ItemEffect_Buff : ItemEffectDataSO
{
    [SerializeField] private BuffEffectData[] buffsToApply;
    [SerializeField] private string source = Guid.NewGuid().ToString();

    private Player_Stats player_Stats;

    public override bool CanBeUsed()
    {
        if (player_Stats == null)
        {
            player_Stats = Player.Instance.playerStats;
        }
        if (player_Stats.CanApplyBuff(source))//如果已经存在的Buff则无法使用
        {
            return true;
        }
        else
        {
            Debug.Log("相同的buff被添加中");
            return false;
        }
    }

    public override void ExecuteEffect()
    {
        player_Stats.ApplyBuff(buffsToApply, source);
    }
}