using UnityEngine;
using System.Collections;
using TopDown;
//using UnityStandardAssets.CrossPlatformInput;

/// <summary>
/// 玩家控制器
/// 注:仅提供通用的功能映射
///不同角色需集成本Controller
///或者说，所有的角色的共有行为都在这里？——Controller里
/// </summary>
public class PlayerController : CharaController//InputAction更为贴切
 {
   [SerializeField]float _inputDamping = 6f;
   [SerializeField]float _inputThreshold = 0.2f;

   [SerializeField]  WeaponHandler _wpHandler;//骑士不死于徒手
                                              //崩坏学园2里面的徽章，无武器的状态下可以打出武器的伤害

    Transform lockTarget;
    public Transform LockTarget
    {
        get { return lockTarget; }
        set
        {

        }
    }


    InteractionLogic _interactionLogic;

     Camera _mainCamera;

    public WeaponHandler GetWeapon { get { return _wpHandler; } }

    float _lastH = 0;
    float _lastV = 0;

    #region Override
    protected override void Awake()
    {
        base.Awake();
    }
    protected override void Start()
    {
        base.Start();
    }

    protected override void Update()
    {
        base.Update();
        HandleSkill();
    }

    protected override void FixedUpdate()
    {
        HandleMovement();
    }
    #endregion


    public override void InitCharacter()
    {
        base.InitCharacter();
        _mainCamera = Camera.main;
        InputManager.useMobileInputOnNonMobile = true;
        
    }

     void HandleMovement()
    {
        Vector3 _input = new Vector3();//0,0,0


        if (IsDead) { return; }

        // Store the input axes.
        float h = InputManager.GetAxis("Horizontal", false);
        float v = InputManager.GetAxis("Vertical", false);

        if (!CanControl || !CanMove)
        {
            h = 0;
            v = 0;
            _lastH = 0;
            _lastV = 0;
        }
        else
        {
            #region you are't going to like this.....
            if (Mathf.Abs(h) < _inputThreshold)
                h = 0;

            if (Mathf.Abs(v) < _inputThreshold)
                v = 0;

            h = Mathf.Lerp(_lastH, h, Time.deltaTime * _inputDamping);
            _lastH = h;

            v = Mathf.Lerp(_lastV, v, Time.deltaTime * _inputDamping);
            _lastV = v;

            // calculate move direction to pass to character
            if (_mainCamera != null)
            {
                // calculate camera relative direction to move:
                _input = v * Vector3.Scale(_mainCamera.transform.forward, new Vector3(1, 0, 1)).normalized + h * _mainCamera.transform.right;
            }
            else
            {
                // we use world-relative directions in the case of no main camera
                _input = v * Vector3.forward + h * Vector3.right;
            }
            #endregion

            Move(new Vector3(h, 0, v));
        }
    }

     void HandleSkill()
    {

        if (IsDead){ return; }


        if (InputManager.GetButtonDown("Jump"))
        {
            if (CanJump)
            {
                Jump();
            }
        }
       

        if (InputManager.GetButtonDown("Fire1"))
        {
           // _Animator.Attack();
        }

        if (InputManager.GetButtonDown("Use"))
        {
           // _Animator.Use();
        }

        float mouseRotation = (Input.GetAxis("Mouse ScrollWheel"));//这个是切换武器的，不再使用
        if (mouseRotation > 0)
        {
            charaAnim.WeaponHolder.EquipNextWeapon();
        }
        else if (mouseRotation < 0)
        {
            charaAnim.WeaponHolder.EquipPrevWeapon();
        }
    }

     void HandleInput()
    {
        // var cam= Camera.main;
        ////鼠标左键
        //if (Input.GetMouseButtonDown(0))
        //{
        //    //射出射线
        //    Ray ray = cam.ScreenPointToRay(Input.mousePosition);
        //    RaycastHit hit;
        //    //如果此时还遇到了可点击层
        //    if (Physics.Raycast(ray, out hit, movementMask))
        //    {
        //        //  moveToAC.MoveToPoint(hit.point);
        //    }
        //}
    }

    }

