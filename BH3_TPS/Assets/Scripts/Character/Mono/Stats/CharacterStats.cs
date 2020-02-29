using UnityEngine;
using UnityEngine.Events;

/// <summary>
/// 角色生命
/// </summary>
public  class CharacterStats : LivingMonoBehavior//取消abstract
{
    //=======Data=================
    [SerializeField] Stat MaxSP;
    [SerializeField] Stat Atk;
    [SerializeField] Stat CriticalChance;
    [SerializeField] Stat AtkRate;
    [SerializeField] Stat MoveSpeed;

    public float AtkCD = 1f;//Count Down

    //=======GET==========================
    public float GetCurSP { get; protected set; }

    //============Events============
    // public event Action OnHPReachZero;//TODO 加入Action集合
    public UnityAction OnDmgPhysic;

    public delegate void AddHPAction();


    #region Override
    public override void HPReachedZero()
    {
        base.HPReachedZero();
        Dead();
    }
    #endregion
    public virtual void AddSP(float amount)
    {

    }

    public virtual void Dead()
    {
        Debug.Log("Dead!");
    }
}
