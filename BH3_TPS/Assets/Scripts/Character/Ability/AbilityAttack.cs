using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class AbilityAttack : State
{
    public UnityAction OnAttack;

     CharacterStats characterStats;//一处引用

    //public void Start()
    //{
    //    characterStats = GetComponent<CharacterStats>();
    //}

    //public void Update()
    //{
    //    characterStats.AtkCD -= Time.deltaTime;
    //}
    public override void OnEnter()
    {
        base.OnEnter();

    }
    public override void Tick()
    {
        
    }
    public void Attack(CharacterStats targetStats)
    {
        if (characterStats.AtkCD<=0)
        {
            
        }
    }



}
