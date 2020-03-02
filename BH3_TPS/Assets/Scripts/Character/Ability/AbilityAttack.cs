using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class AbilityAttack : Ability
{
    public UnityAction OnAttack;


    //public void Start()
    //{
    //    characterStats = GetComponent<CharacterStats>();
    //}

    //public void Update()
    //{
    //    characterStats.AtkCD -= Time.deltaTime;
    //}

    public override void Tick(GameObject target)
    {
        
    }

    public void Attack(CharacterStats targetStats)
    {
        if (targetStats.AtkCD<0)//读秒
        {
            targetStats.AtkCD -= Time.deltaTime;
        }
    }


}
