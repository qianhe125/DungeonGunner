using UnityEngine;

public class Enemy_VFX : Entity_VFX
{
    [SerializeField] GameObject enemyAlert;

    public void EnableAttackAlert(bool enable) =>enemyAlert.SetActive(enable);
}
