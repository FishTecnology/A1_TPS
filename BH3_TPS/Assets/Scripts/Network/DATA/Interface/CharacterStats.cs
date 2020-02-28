using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

/// <summary>
/// 角色生命
/// </summary>
public  class CharacterStats : LivingMonoBehavior//取消abstract
{
    [SerializeField] Stat MaxHP;
    [SerializeField] Stat MaxSP;
    [SerializeField] Stat Atk;
    [SerializeField] Stat CriticalChance;
    [SerializeField] Stat AtkRate;
    public float AtkCD = 1f;//Count Down

    [SerializeField] Stat Def;

    [SerializeField] Stat MoveSpeed;

    [SerializeField] bool _invincible = false;

    public float GetCurHP { get; protected set; }
    public float GetCurSP { get; protected set; }
   // public bool IsDead { get; private set; }

    #region 事件派发
    public UnityAction OnHPReachZero;
    // public event Action OnHPReachZero;//TODO 加入Action集合

    public delegate void AddHPAction();

    public UnityAction OnAddHP;
    public UnityAction OnSubHP;
    public UnityAction OnHitNormal;//普通攻击

    #endregion

    #region UnityThread
    public virtual void Awake()
    {
        Init();//TODO ConfigMgr
        MaxHP.OnStatsChange += TEST;
    }
    public virtual void Start() { }
    public virtual void Update()
    {

    }
    //private void FixedUpdate()
    //{
        //几乎不用
    //}
    #endregion

    //TODO 初始化操作？ SC能自己完成？DB能操作？
    public void Init()
    {
        GetCurHP = MaxHP.GetValue();
    }
    public void ReduceHP(float damage)
    {
        damage -= Def.GetValue();//先穿透护甲，并保证伤害不为0
        damage = Mathf.Clamp(damage, 0, int.MaxValue);

        GetCurHP -= damage;

        if (OnHitNormal!=null)
        {
            OnHitNormal.Invoke();
        }

        Debug.Log(transform.name + "takes" + damage + "damage.");//测试

        if (GetCurHP <= 0)
        {
            //触发死亡事件
            OnHPReachZero?.Invoke();
            /* 用法：在另外一端 eg:player,enemy中
             *  stats.OnHealthReachedZero += Die;
             *  然后把各自私有的函数传入
             *         void Die() {
		            //SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
	            }
             */

            Debug.Log("Character Dead!");
        }
    }
    //public void ReduceHP(float damage,)
    public void AddHP(float heal)
    {
        GetCurHP += heal;
        GetCurHP = Mathf.Clamp(GetCurSP, 0, MaxHP.GetValue());
        if (OnAddHP!=null)
        {
            OnAddHP.Invoke();
        }
    }


    public void TEST()
    {
        Debug.Log("Value changed!");
    }
}
