using UnityEngine;
using UnityEngine.Events;

[RequireComponent(typeof(CharacterStats))]
[RequireComponent(typeof(Locomotion))]
public abstract class CharaController : MonoBehaviour{
    //A DATA读入分配
    protected CharacterStats charaStats;    
    protected CharacterAniamtor charaAnim; 
    protected Locomotion loco;
    protected bool _canControl = true;

    // public LayerMask movementMask;//可点击层
    //    public LayerMask iteractionMask;

    //B FSM执行
    //public State[] fsm;//Like Behavior Graph?

    // protected FSMSystem fsm;

    public StateSystem charaFSM = new StateSystem();// [SerializeField]protected 
    //C 事件监听

    public UnityAction<float> OnHit;


    //==========Get================


    public CharaController GetController { get { return this; } }
    public CharacterStats GetStats { get { return charaStats; } }
    public CharacterAniamtor GetAniamtor { get { return charaAnim; } }
    public Locomotion GetLocomotion { get { return loco; } }


    public  bool CanControl{ 
        get{return _canControl;}
        set{ _canControl = value;}
     }
    //TODO 凡不涉及综合判断的均划归至Locomotion
    public  bool IsGround {
       get { return loco.IsGround; }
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
        get { return charaStats.IsDead; } }

    #region Unity Thread
    protected virtual void Awake()
    {
        InitCharacter();

        charaFSM.InitFSM(this.gameObject);

    }
    protected virtual void Start()
    {

    }
    protected virtual void Update() {
       charaFSM.Tick(this.gameObject,charaFSM.GetCurState);   
    }
    protected virtual void FixedUpdate() { 
    
    }
    #endregion

    public virtual void InitCharacter()
    {
        if (!Application.isPlaying) { return; }

        //if (chara == null)
        //{
        //    chara = target.GetComponent<CharaController>();
        //}
        //else
        //{
        //    Debug.Log("No Controller found, deactiviating this controller");
        //    target.SetActive(false);
        //}
        if (charaAnim == null)
        {
            charaAnim = GetComponentInChildren<CharacterAniamtor>();
        }
        else
        {
            Debug.Log("No pawn found, deactiviating this controller");
            gameObject.SetActive(false);
        }

        if (charaStats == null)
        {
            charaStats = GetComponent<CharacterStats>();
        }
        else
        {
            Debug.Log("No stats found, deactiviating this controller");
           gameObject.SetActive(false);
        }

        if (loco == null)
        {
            loco = GetComponent<Locomotion>();
        }
        else
        {
            Debug.Log("No locomotion found, deactiviating this controller");
            gameObject.SetActive(false);
        }

        // RegisterEvent();
    }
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
            charaAnim.Move(input);
            loco.Move(input);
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

