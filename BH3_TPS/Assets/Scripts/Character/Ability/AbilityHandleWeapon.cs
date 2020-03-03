using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;


public class AbilityHandleWeapon : Ability//刀啊，枪啊，拳套啊
{
    public Weapon InitalWeapon;
    public Transform WeaponAttachPoint;
    public UnityAction OnAttack;


    //public void Start()
    //{
    //    characterStats = GetComponent<CharacterStats>();
    //}

    //public void Update()
    //{
    //    characterStats.AtkCD -= Time.deltaTime;
    //}
    public Weapon GetCurWeapon { get; set; }

    #region override
    public override void OnEnter(GameObject target)
    {
        base.OnEnter(target);
        if (WeaponAttachPoint==null)
        {
            WeaponAttachPoint = target.transform;
        }
    }
    #endregion

    public virtual void Init(GameObject target)
    {

    }

    //Disagree
    public void HandleInput()
    {
        //ConditionsCheck
    }

    public virtual void Attack(CharacterStats targetStats)
    {
        if (targetStats.AtkCD<0)//读秒
        {
            targetStats.AtkCD -= Time.deltaTime;
            GetCurWeapon.Attack();
        }
    }

    public virtual void StopAttack()
    {

    }
    public virtual void ChangeWeapon(Weapon newWeapon)
    {

    }
    //UI=>UpdateAmmoDisplay
}
