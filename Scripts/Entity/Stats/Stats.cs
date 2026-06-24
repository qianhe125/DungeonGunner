using NUnit.Framework;
using Sirenix.OdinInspector;
using System;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

[Serializable]
public class Stats
{
    [SerializeField] float baseValue;
    [SerializeField] List<StatModifier> modifiers = new();
    [SerializeField,ReadOnly] float finalValue;
     bool needToCalculate = true;
    public float GetValue()
    {
        if(needToCalculate)
        {
            UpdateFinalValue();
            needToCalculate=false;
        }
        
        return finalValue;
    }
    public void SetBaseValue(float value)
    {
        baseValue= value;
    }
    public void AddModifier(float value,String source)
    {
        modifiers.Add(new StatModifier(value, source));
        needToCalculate = true;
    }
    public void RemoveModifier(String source)
    {
        modifiers.RemoveAll(modifier => modifier.source == source);
        needToCalculate = true;
    }
    private void UpdateFinalValue()
    {
        finalValue = baseValue;
        foreach (StatModifier modifier in modifiers)
        {
            finalValue += modifier.value;
        }
    }
}
[Serializable]
public class StatModifier
{
    public float value;
    public String source;
    public StatModifier(float value, String source)
    {
        this.value= value;
        this.source = source;
    }
}