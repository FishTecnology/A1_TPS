using UnityEngine;
using System.Collections;

/// <summary>
/// 物体生命
/// </summary>
public class LivingMonoBehavior : MonoBehaviour{


    [SerializeField] float _maxHealth = 100f;
    [SerializeField] bool _invincible = false;



    public delegate void AddHealthAction();
   public static event TakeDamageAction OnAddHealthEvent;

   public delegate void TakeDamageAction();
   public static event TakeDamageAction OnTakeDamageEvent;

   public delegate void DeathAction();
   public static event DeathAction OnDeathEvent;

    protected virtual void OnAddHealth() { }
    protected virtual void OnTakeDamage() { }
    protected virtual void OnDeath() { }

   public bool IsDead { get; private set; }

    private float _health;

        protected virtual void Start()
        {
            _health = _maxHealth;
        }

        protected virtual void Update()
        {

        }

    #region 物件

    protected virtual bool GetCanTakeDamage(UnityEngine.GameObject doer, Vector3 position)
    {
        return true;
    }

    public void AddHealth(float amount)
    {
        _health = Mathf.Min(_health += amount, _maxHealth);

        OnAddHealth();

        OnAddHealthEvent?.Invoke();//语法糖
    }


    public void DeductHealth(float amount)
    {
        DeductHealth(amount, null, transform.position);
    }

    public void DeductHealth(float amount, UnityEngine.GameObject doer)
    {
        DeductHealth(amount, doer, transform.position);
    }

    public void DeductHealth(float amount, UnityEngine.GameObject doer, Vector3 position)
    {
        if (!_invincible && GetCanTakeDamage(doer, position))
        {
            _health = Mathf.Max(_health -= amount, 0);
            OnTakeDamage();

            //if (OnTakeDamageEvent != null)
            //    OnTakeDamageEvent();

            OnTakeDamageEvent?.Invoke();//语法糖

            if (_health <= 0)
            {
               // TriggerDead();
            }
        }
    }

    //protected void TriggerDead()
    //{ 移交至DeadState
    //}

    #endregion

} 

