using UnityEngine;
using UnityEngine.Events;

[RequireComponent(typeof(CharacterStats))]
[RequireComponent(typeof(Locomotion))]
public abstract class Controller : MonoBehaviour{
    //A DATA读入分配
    protected CharacterStats _stats;
    protected CharacterAniamtor _Animator;
    protected Locomotion _locomotion;

    // public LayerMask movementMask;//可点击层
    //    public LayerMask iteractionMask;

    //B FSM执行
    //public State[] fsm;//Like Behavior Graph?

    // protected FSMSystem fsm;

    protected StateSystem fsm = new StateSystem();
    //C 事件监听

    public UnityAction<float> OnHit;


    //==========Get================

    public Controller GetController { get { return this; } }

    protected  bool _canControl = true;
    public  bool CanControl{ 
        get{return _canControl;}
        set{ _canControl = value;}
     }
    public  bool IsGround {
       get { return _locomotion.IsGround; }
    }
    public  bool CanJump
    {
        get { return true; }
    }
    public bool CanMove
    {
        get { return true; }
    }
    public virtual  bool IsDead {
        get { return _stats.IsDead; } }

    #region Unity Thread
    protected virtual void Awake()
    {
        InitCharacter();
    }
    protected virtual void Start()
    {

    }
    protected virtual void Update() {
        //  fsm.CurrentState.Tick();
     
    }
    protected virtual void FixedUpdate() { 
    
    }
    #endregion
    public virtual void InitCharacter()
    {
        if (!Application.isPlaying) { return; }

        _Animator = GetComponentInChildren<CharacterAniamtor>();
        if (_Animator == null)
        {
            Debug.Log("No pawn found, deactiviating this controller");
            gameObject.SetActive(false);
        }

        _stats = GetComponent<CharacterStats>();
        if (_stats == null)
        {
            Debug.Log("No stats found, deactiviating this controller");
        }

        _locomotion = GetComponent<Locomotion>();
        if (_locomotion==null)
        {
            Debug.Log("No locomotion found, deactiviating this controller");
        }
        InitFSM();
        RegisterEvent();
    }
//==================Unity Callback================
    public void OnCollisionEnter(Collision col)
    {
        
    }
    protected virtual void InitFSM()
    {
      //  fsm = new FSMSystem();

       // AttackState attackState = new AttackState();
    }
    
    protected virtual void RegisterEvent()//注册基础必备的Event
    {
        
    }
    //================通用行为事件=========


    protected virtual void Move(Vector3 input)
    {
        if (CanControl&&!IsDead)
        {
            _Animator.Move(input);
            _locomotion.Move(input);
        }
     
    }

    protected virtual void Jump()
    {/* jump needs to be called after move
        cause it effects the grounded values etc., 
        it also needed to be called in fixed update
        */
    Debug.Log("Jump is decrepted will be changing to state");
    }

   
    protected virtual void Use()
    {
        //Debug.Log("使用模块正在开发中");
        //if (_interactionLogic != null)
        //{
        //    IUseable useableObject = _interactionLogic.UseableObject;
        //    if (useableObject != null && useableObject.CanBeUsed(gameObject) && (Time.time >= _lastUseTime + _useWaitTime))
        //    {
        //        _lastUseTime = Time.time;
        //        useableObject.OnUse(gameObject);
        //    }
        //}
    }

}

