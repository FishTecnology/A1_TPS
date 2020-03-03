using System;
using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Random = UnityEngine.Random;

public class Weapon : MonoBehaviour
    {
    public string WeaponName;
    public enum TriggerMode
    {
        Semi, Auoto
    }

    public bool useMag;
    public int magSize;

    //握把
    public Transform LeftHandle;
    public Transform RightHandle;

    public WeaponData wpData;

    //Weapon Config not interested
    public Transform firePos;

    [Header("SFX")]
    public AudioClip[] attackFx;
    public AudioClip emptyFx;
    public AudioClip clipInFx;
    public AudioClip clipOutFx;

    //Listteners
    //====DATA=========
    //public WeaponData wpData;
    //=========FSM
    public StateSystem wpFSM = new StateSystem();

    [Header("Config")]
        [SerializeField]
        protected int _damageOnHit = 10;
        [SerializeField]
        protected float _forceOnImpact = 5000f;
        [SerializeField]
        protected Texture2D _icon;
        [SerializeField]
        protected List<AudioClip> _sounds;
        [SerializeField]
        protected Transform _hitTransform;
        [SerializeField]
        protected UnityEngine.GameObject _hitPrefab;

        protected UnityEngine.GameObject _player;
        public UnityEngine.GameObject Player {
        get { return _player;}
        set{ _player = value;}
        }

        protected bool _isAttacking;
        protected float _lastAttack;
        protected AudioSource _audioObject;
        protected BoxCollider _collider;
    void Awake()
    {
        wpFSM.InitFSM(gameObject);
    }

        void Start()
        {
            _collider = GetComponentInChildren<BoxCollider>();
          //  _collider.enabled = false;
            _isAttacking = false;

            if (!_hitTransform)
                _hitTransform = transform;
        }

        void Update()
    {
        wpFSM.Tick(this.gameObject,wpFSM.GetCurState);
    }

        void OnTriggerEnter(Collider other)
        {
        Debug.Log(other.tag.ToString());
            if (_isAttacking && !other.isTrigger && !other.CompareTag("Player"))
            {
                Attack(other.gameObject);
            }
        }

        void OnTriggerExit(Collider other)
        {
        }
    #region ???
    public virtual void SetAttacking(bool state)
    {
        if (!gameObject.activeSelf && !_collider)
            return;

        _collider.enabled = state;
        _isAttacking = state;
    }

    protected void Attack(UnityEngine.GameObject enemy)
    {
        Debug.Log("Attack!");
        if (!gameObject.activeSelf)
            return;

        if (enemy.GetComponent<Rigidbody>())
        {
            Vector3 direction = (enemy.transform.position - transform.position);
            enemy.GetComponent<Rigidbody>().AddForce(direction.normalized * _forceOnImpact);
        }

        // find parent
        CharacterStats enemyHealth = enemy.GetComponentInChildren<CharacterStats>();
        if (enemyHealth && !enemyHealth.IsDead)
        {
            //  enemyHealth.ReduceHP(_damageOnHit, _player);
        }



        if (_hitPrefab)
        {
            UnityEngine.GameObject hitObject = (UnityEngine.GameObject)Instantiate(_hitPrefab, _hitTransform.position, Quaternion.identity);
        }


        PlayAttackSound(_hitTransform.position);
    }

    public virtual bool IsReady()
    {
        return gameObject.activeSelf && !_isAttacking;
    }

    protected virtual void PlayAttackSound(Vector3 position)
    {

        if (_sounds.Any())
        {
            AudioSource.PlayClipAtPoint(_sounds[Random.Range(0, _sounds.Count - 1)], position);
        }
    }
    #endregion

    public virtual void Init()
    {
        if (wpData == null)
        {
            Debug.LogWarning("未载入数据，请检查！");//TODO ResourceManager进行加载
        }
    }
    public virtual void Attack()//丰富多样的攻击方式，此处仅做参考
    {
        // Debug.Log("Fire will be launch in" + firePos+" and will cause"+wpData.GetDamage);
        //Raycast Shot
        RaycastHit hitInfo;
        if (Physics.Raycast(firePos.transform.position, firePos.transform.forward, out hitInfo))
        {
            Debug.Log(hitInfo.collider.gameObject.name);
        }

    }
    public virtual void Reload() { }
} 

