using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class ActionCharacterAttack : IAction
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



    public void Attack(CharacterStats targetStats)
    {
        if (characterStats.AtkCD<=0)
        {
            
        }
    }

    public override void Execute(GameObject target)
    {
        throw new System.NotImplementedException();
    }
}
