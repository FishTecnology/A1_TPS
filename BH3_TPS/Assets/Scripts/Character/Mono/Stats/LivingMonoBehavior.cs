using UnityEngine;
using UnityEngine.Events;


/// <summary>
/// 物体生命
/// </summary>
public class LivingMonoBehavior : MonoBehaviour{
    //=======Data=================
    [SerializeField] Stat MaxHP;
    [SerializeField] Stat Def;    //TODO 此处请确认护甲是针对HP作用的
    [SerializeField] bool _invincible = false;

    //===================GET================
    public bool IsDead { get; private set; }
    public float GetCurHP { get; protected set; }
    protected virtual bool GetCanTakeDamage(UnityEngine.GameObject doer, Vector3 position)
    {
        return true;
    }
    //========Events================

    // public delegate void AddHealthAction();
    //public static event TakeDamageAction OnAddHealthEvent;

    //public delegate void TakeDamageAction();
    //public static event TakeDamageAction OnTakeDamageEvent;

    //public delegate void DeathAction();
    //public static event DeathAction OnDeathEvent;

    public UnityAction OnAddHP;
    public UnityAction OnSubHP;
    public UnityAction OnHPReachZero;

    //protected virtual void OnAddHP() { }
    //protected virtual void OnTakeDamage() { }
    //protected virtual void OnHPReachedZero() { }

    private float curHP;

    #region Override
    protected virtual void Start() {
        InitStats();
    }
    protected virtual void Update(){

    }
    protected virtual void InitStats()//TODO ConfigMgr
    {    
        //TODO 初始化操作？ SC能自己完成？DB能操作？
        curHP = MaxHP.GetValue();
        GetCurHP = MaxHP.GetValue();

        MaxHP.OnStatsChange += TEST;
    }
    #endregion

    public void AddHP(float amount)
    {
        curHP = Mathf.Min(curHP += amount, MaxHP.GetValue());

        if (OnAddHP!=null)
        {
            OnAddHP.Invoke();
        }
    }

    //==============Public=============
    public void ReduceHP(float damage)
    {
        ReduceHP(damage, null, transform.position);
    }

    public void ReduceHP(float damage, UnityEngine.GameObject doer)
    {
        ReduceHP(damage, doer, transform.position);
    }
    //TODO 请确认伤害的对象是针对HP

    public void ReduceHP(float damage, UnityEngine.GameObject doer, Vector3 position)
    {
        if (!_invincible && GetCanTakeDamage(doer, position))
        {
            damage -= Def.GetValue();//先穿透护甲，并保证伤害不为0
            damage = Mathf.Clamp(damage, 0, int.MaxValue);

            curHP = Mathf.Max(curHP -= damage, 0);
            if (OnSubHP!=null)
            {
                OnSubHP.Invoke();

            }
            if (curHP <= 0)
            {
                HPReachedZero();
 
            }
        }
    }


    public virtual void HPReachedZero()
    {
        OnHPReachZero.Invoke();
        /* 关于UnityAction用法：在另外一端 eg:player,enemy中
*  stats.OnHealthReachedZero += Die;
*  然后把各自私有的函数传入
*         void Die() {
//SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
}
*/
    }

    // =============test=================
     void TEST()
    {
        Debug.Log("Value changed!");
    }
} 

