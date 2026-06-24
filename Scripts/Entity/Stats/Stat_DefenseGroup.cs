using System;
using UnityEngine;

[Serializable]
public class Stat_DefenseGroup
{
    //物理防御
    public Stats armor;//护甲值
    public Stats evasion;//闪避值

    //元素抵抗
    public Stats fireRes;
    public Stats iceRes;
    public Stats lightningRes;
}
