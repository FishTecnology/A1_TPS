using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class WeaponBase:MonoBehaviour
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

    //Unity Thread
    public virtual void Awake()
    {

    }
    public virtual void Update()
    {

    }

    public virtual void FixedUpdate()
    {

    }

    public virtual void Init() {
        if (wpData==null)
        {
            Debug.LogWarning("未载入数据，请检查！");//TODO ResourceManager进行加载
        }      
    }
    public virtual void Fire() {
       // Debug.Log("Fire will be launch in" + firePos+" and will cause"+wpData.GetDamage);
        //Raycast Shot
        RaycastHit hitInfo;
        if (Physics.Raycast(firePos.transform.position,firePos.transform.forward,out hitInfo))
        {
            Debug.Log(hitInfo.collider.gameObject.name);
        }

    }
    public virtual void Reload() { }

}
