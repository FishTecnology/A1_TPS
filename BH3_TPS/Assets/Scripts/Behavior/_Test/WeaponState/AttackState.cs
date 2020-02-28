using UnityEngine;
using System.Collections;

public class AttackState : FSMState
{
    //平A
    //由于每个角色的具体行为不尽相同，这里仅保留公共部分
    private PlayerController _player;

    private bool _attack = false;


    public bool IsAttacking { get { return _attack; }  }

    public event System.Action OnAttack;

    public AttackState(PlayerController player)
    {
        _player = player;
    }


    public override void Tick()
    {
        Attack();
        CheckConditions();
    }


    //https://github.com/Brackeys/RPG-Tutorial/blob/master/Finished%20Project/Assets/Scripts/CharacterCombat.cs

    //1 处理Update中

    public void Attack()
    {
       
        Debug.Log("攻击模块正在开发中");
        if (_player.GetWeapon && _player.GetWeapon.IsPrimaryWeaponReady())
        {
            //  _attack = true;
            OnAttack.Invoke();
        }
        _attack = false;//Animator 锁
    }

   public void CheckConditions()
    {
        if (_player)
        {

        }
    }

    void AttackStart(string attackName)
    {
       _player._weaponHolder.SetPrimaryWeaponAttacking(true);
    }

    void AttackEnd(string attackName)
    {
        _player._weaponHolder.SetPrimaryWeaponAttacking(false);
    }
}
