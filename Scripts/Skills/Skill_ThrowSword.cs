using Sirenix.OdinInspector;
using UnityEngine;

public class Skill_ThrowSword : Skill_Base
{
    [Title("是否应该剑反"), ReadOnly] public bool canComeback;
    [Title("是否超出最大距离"), ReadOnly] public bool outOfMixDistance;
    [Title("当前的抛掷力度"), ReadOnly] public float currentThrowPower;

    [SerializeField, Title("飞剑返回位置"), Required, BoxGroup("预制体")] public Transform swordHolderPos;
    [SerializeField, Title("飞剑预制体"), Required, BoxGroup("预制体")] private GameObject normalSwordPrefab;
    [SerializeField, Title("升级预制体_1"), Required, BoxGroup("预制体")] private GameObject pierceSwordPrefab;
    [SerializeField, Title("升级预制体_2"), Required, BoxGroup("预制体")] private GameObject spinSwordPrefab;
    [SerializeField, Title("升级预制体_3"), Required, BoxGroup("预制体")] private GameObject bounceSwordPrefab;
    [SerializeField, Title("轨迹点"), Required, BoxGroup("预制体")] private GameObject predictionDot;

    [SerializeField, Title("可穿透敌人的数量"), BoxGroup("PierceSword")] public int pierceAmount { get; private set; } = 2;
    [SerializeField, PropertyRange(1, 10f), BoxGroup("PierceSword")] private float pierceThrowPower = 5;

    [Title("回旋飞剑的最大距离"), PropertyRange(0.1, 25), BoxGroup("SpinSword")] public int maxSpinDistance = 20;
    [Title("每秒攻击的次数"), BoxGroup("SpinSword")] public float attackPerSecond = 6f;
    [Title("可以存在的时间"), PropertyRange(2f, 10f), BoxGroup("SpinSword")] public float existTime = 5f;
    [SerializeField, PropertyRange(1, 10f), BoxGroup("SpinSword")] private float spinThrowPower = 5;

    [Title("弹射速度"), PropertyRange(0.1, 25), BoxGroup("BounceSword")] public float bounceSpeed = 15f;
    [Title("感知距离"), PropertyRange(0.1, 25), BoxGroup("BounceSword")] public float detectedDistance = 10f;
    [Title("最大弹射数"), PropertyRange(0.1, 25), BoxGroup("BounceSword")] public int bounceCount = 3;
    [SerializeField, PropertyRange(1, 10f), BoxGroup("BounceSword")] private float bounceThrowPower = 5;

    [SerializeField, Title("投掷力度"), PropertyRange(1, 10f), BoxGroup("抛掷信息")] private float regularThrowPower = 5f;
    [SerializeField, Title("轨迹点数量"), BoxGroup("抛掷信息")] private int numberOfDots = 20;
    [SerializeField, Title("轨迹点之间的间隔"), BoxGroup("抛掷信息")] private float spaceBetweenDots = .05f;

    [Title("剑反的每帧移动距离"), PropertyRange(0.1, 2f), BoxGroup("剑反")] public float comebackMoveDistance = 0.5f;
    [Title("剑最大飞出的距离"), PropertyRange(0.1, 35), BoxGroup("剑反")] public float maxDistanceAllowed = 15f;
    [Title("剑反是否有伤害"), BoxGroup("剑反")] public bool comebackHasDamage;

    private float swordGravity = 3.5f;
    private Transform[] dots;
    private Vector2 confirmedDirection;
    private SkillObject_Sword currentSword;

    protected override void Awake()
    {
        base.Awake();
        GenerateDots();
        swordGravity = normalSwordPrefab.GetComponent<Rigidbody2D>().gravityScale;
    }

    public void SetSwordLayer() => currentSword.SetSpriteLayer();

    public bool SwordIsEmpty() => currentSword == null;

    public void SwordCanComeback() => currentSword.SwordShouldComeback();

    public void SetEnableComeback(bool enable) => canComeback = enable;

    public void OutOfMixDistance(bool enable) => outOfMixDistance = enable;

    public override bool CanUseThisSkill()
    {
        UpdateThrowPower();
        if (currentSword != null)
        {
            SetEnableComeback(true);
            return false;
        }
        return base.CanUseThisSkill();
    }

    public void ThrowShard()
    {
        var swordPrefab = GetSwordPrefab();
        if (swordPrefab == null)
        {
            Debug.Log("剑预制体为空");
            return;
        }
        GameObject swordObj = Instantiate(swordPrefab, dots[1].position, Quaternion.identity);
        currentSword = swordObj.GetComponent<SkillObject_Sword>();
        currentSword.SetupSword(this, GetThrowPower());
        SetSkillOnCooldown();
    }

    private GameObject GetSwordPrefab()
    {
        if (upgradeType == SkillUpgradeType.SwordThrow)
        {
            return normalSwordPrefab;
        }
        else if (upgradeType == SkillUpgradeType.SwordThrow_Pierce)
        {
            return pierceSwordPrefab;
        }
        else if (upgradeType == SkillUpgradeType.SwordThrow_Spin)
        {
            return spinSwordPrefab;
        }
        else if (upgradeType == SkillUpgradeType.SwordThrow_Bounce)
        {
            return bounceSwordPrefab;
        }
        return null;
    }

    private void UpdateThrowPower()
    {
        currentThrowPower = upgradeType switch
        {
            SkillUpgradeType.SwordThrow => regularThrowPower,
            SkillUpgradeType.SwordThrow_Spin => spinThrowPower,
            SkillUpgradeType.SwordThrow_Pierce => pierceThrowPower,
            SkillUpgradeType.SwordThrow_Bounce => bounceThrowPower,
            _ => regularThrowPower
        };
    }

    private Vector2 GetThrowPower() => confirmedDirection * currentThrowPower * 10f;

    public void PredictionTrajectory(Vector2 direction)
    {
        for (int i = 0; i < numberOfDots; i++)
        {
            dots[i].transform.position = GetTrajectoryPoint(direction, i * spaceBetweenDots);
        }
    }

    private Vector2 GetTrajectoryPoint(Vector2 direction, float t)
    {
        float scaleThrowPower = currentThrowPower * 10f;
        //切线速度
        Vector2 initialVelocity = direction * scaleThrowPower;
        //竖直距离
        Vector2 gravityEffect = 0.5f * Physics.gravity * swordGravity * (t * t);
        //实际运动距离
        Vector2 prediction = initialVelocity * t + gravityEffect;
        //抛点位置
        Vector2 playerPosition = transform.root.position;

        return playerPosition + prediction;
    }

    public void ConfirmTrajectory(Vector2 direction) => confirmedDirection = direction;

    public void EnableDots(bool enable)
    {
        foreach (var dot in dots)
        {
            dot.gameObject.SetActive(enable);
        }
    }

    private void GenerateDots()
    {
        dots = new Transform[numberOfDots];
        for (int i = 0; i < numberOfDots; i++)
        {
            var dot = Instantiate(predictionDot, predictionDot.transform.position, predictionDot.transform.rotation);
            dots[i] = dot.transform;
            dot.SetActive(false);
        }
    }
}