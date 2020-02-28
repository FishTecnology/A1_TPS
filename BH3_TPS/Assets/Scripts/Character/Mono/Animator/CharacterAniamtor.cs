using UnityEngine;
using System.Collections;
using System.Collections.Generic;

/// <summary>
/// 
/// </summary>
public class CharacterAniamtor : MonoBehaviour
//LivingMonoBehavior
//去除Abstract
{
    public List<string> _animatorParameters { get; protected set; }

    public bool useDefaultMecanim = true;

    [SerializeField]
    protected float _attackWaitTime = 0.5f;

    protected float _lastAttackTime;
    protected float _lastUseTime;
    protected bool _attack;
    protected bool _isAttacking;

    protected float _speed = 1;//TODO  改由CharacterState赋值

    protected Animator _animator;


    /// <summary>
    /// 等待外部输入判断是否在攻击，是否需要播放攻击动画
    /// </summary>
    public bool IsAttacking
    {
        get
        {
            return _isAttacking;
        }
        protected set
        {
            _isAttacking = value;
        }
    }

    protected float _currentSpeed;
    public float CurrentSpeed
    {
        get
        {
            return _currentSpeed;
        }
        protected set
        {
            _currentSpeed = value;
        }
    }

    protected bool _onGround = true;
    public bool IsOnGround
    {
        get { return _onGround; }
    }

    public virtual bool CanMove
    {
        get { return true; }
    }

    //=============================Interact===================

    protected WeaponHandler _weaponHolder;
    public WeaponHandler WeaponHolder
    {
        get { return _weaponHolder; }
    }
    protected InteractionLogic _interactionLogic;

    //===================通用状态机能============

    //public abstract void Move(Vector3 input);
    //public abstract void Jump();
    //public abstract void Attack();
    //public abstract void Use();


    protected void Start()
    {
        // base.Start();
        SetUpAnimator();

        _weaponHolder = GetComponentInChildren<WeaponHandler>();
        _interactionLogic = GetComponentInChildren<InteractionLogic>();
    }


    void SetUpAnimator()
    {
        _animator = GetComponent<Animator>();

        // we use avatar from a child animator component if present
        // (this is to enable easy swapping of the character model as a child node)
        foreach (var childAnimator in GetComponents<Animator>())
        {
            if (childAnimator != _animator)
            {
                _animator.avatar = childAnimator.avatar;
                Destroy(childAnimator);
                break;
            }
        }
    }

    protected void Update()
    {
        //  base.Update();
        IsAttacking = _animator.GetCurrentAnimatorStateInfo(0).IsName("Attack");

        _animator.SetBool("Attack", _attack);
        //_animator.SetFloat("Speed", _currentSpeed);
        UpdateAnimator();
    }
    //===============ANIMATOR==========
    protected void LateUpdate()
    {
        _animator.SetBool("Hurt", false);
    }

    protected void OnTakeDamage()
    {
        _animator.SetBool("Hurt", true);
    }

    protected void OnDeath()
    {
        _animator.SetFloat("Speed", 0);
        _animator.SetBool("Death", true);
    }

    protected void TriggerDead()
    {

    }

    void UpdateAnimator()
    {
        AnimatorStateInfo animState = _animator.GetCurrentAnimatorStateInfo(0);
        AnimatorStateInfo animState1 = _animator.GetCurrentAnimatorStateInfo(1);

        
        _animator.SetBool("OnGround", _onGround);
     
        //_animator.SetFloat("Jump", _rigidbody.velocity.y);

        // calculate which leg is behind, so as to leave that leg trailing in the jump animation
        // (This code is reliant on the specific run cycle offset in our animations,
        // and assumes one leg passes the other at the normalized clip times of 0.0 and 0.5)
        float runCycle = Mathf.Repeat(animState.normalizedTime, 1);
        float jumpLeg = (runCycle < 0.5f ? 1 : -1);
        if (_onGround)
        {
            _animator.SetFloat("JumpLeg", jumpLeg);
        }

        _animator.SetBool("Crouch", false);

        if (_attack)
        {
            if (Random.Range(1, 100) <= 10)
            {
                _animator.SetBool("Attack", false);
                _animator.SetBool("SpecialAttack", true);
            }
            else
            {
                _animator.SetBool("Attack", true);
                _animator.SetBool("SpecialAttack", false);
            }

        }
        else
        {
            _animator.SetBool("Attack", false);
            _animator.SetBool("SpecialAttack", false);

        }

        //_animator.SetBool("Using", _using);

        //_onAttackAnimation = animState.IsName("Attack") || animState.IsName("SpecialAttack");
        //_onUsingAnimation = animState1.IsName("Using");
        //_onJumpUpAnimation = animState.IsName("Climbing.Jump Up");
    }


    public void Move(Vector3 input)
    {
        Debug.Log("动画系统已驱动");
        _animator.SetFloat("Speed", input.magnitude * _speed, 0f, Time.deltaTime);
    }
}
