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
public class PlayerController : Controller
    {
        [SerializeField]
        float _inputDamping = 6f;
        [SerializeField]
        float _inputThreshold = 0.2f;

      public  WeaponHandler _weaponHolder;

        InteractionLogic _interactionLogic;

        UnityEngine.GameObject _mainCamera;

        float _lastH;
        float _lastV;
         Vector3 _input;

    bool _jump;

    public WeaponHandler GetWeapon { get { return _weaponHolder; } }


    #region Override
    protected override void Awake()
    {
        base.Awake();
        Init();
    }
    protected override void Start()
    {
        base.Start();
    }

    protected override void Update()
    {
        HandleSkill();
    }

    protected override void FixedUpdate()
    {
        HandleMovement();
    }
    #endregion


    public void Init()
    {

        _mainCamera = GameObject.FindGameObjectWithTag("MainCamera");
        InputManager.useMobileInputOnNonMobile = true;
    }

    public void HandleMovement()
    {
        if (IsDead)
            return;

        // Store the input axes.
        float h = InputManager.GetAxis("Horizontal", true);
        float v = InputManager.GetAxis("Vertical", true);

        if (!CanControl || !_Animator.CanMove)
        {
            h = 0;
            v = 0;
            _lastH = 0;
            _lastV = 0;
        }
        else
        {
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
        }

        OnMove.Invoke(new Vector3(v,0,h));
    }

    public void HandleSkill()
    {

        if (IsDead)
            return;

        if (InputManager.GetButtonDown("Jump"))
        {
            //Can Jump?
        }
        if (_jump)// // jump needs to be called after move cause it effects the grounded values etc., it also needed to be called in fixed update
        {
            Jump();
        }
        _jump = false;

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
            _Animator.WeaponHolder.EquipNextWeapon();
        }
        else if (mouseRotation < 0)
        {
            _Animator.WeaponHolder.EquipPrevWeapon();
        }
    }

    public void HandleInput()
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

