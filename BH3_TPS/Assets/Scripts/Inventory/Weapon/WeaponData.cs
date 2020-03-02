using UnityEngine;
using System.Collections;
using UnityEngine.Events;


[CreateAssetMenu(menuName ="Character/Weapon")]
public class WeaponData : IteamData
{
   public  enum FireMode
    {
        Raycast,
        Projectile
    }



    [SerializeField] FireMode fireMode;
  
    [SerializeField] int damage;
    [SerializeField] int range;
    [SerializeField] float fireRate = 0.3f;
    //Reload
 [SerializeField] float reloadDuration;
    //Ammon
    [SerializeField] float detectFullAmmoDuration;//检测弹药是否满的间隔时间
    [SerializeField] bool infinityAmmo;
    [Range(1,999)]
    [SerializeField] int maxAmmo;
    [Range(1, 999)]
    [SerializeField] int maxCarryAmmo;//最大携弹量
    [Range(1, 100)]
    [SerializeField] int magzineSize;//弹夹容量

    //ShotGun
    public int spread;

    private int curAmmo;
   
    //Actions
    public UnityEvent onMagzineReachZero;

    public int GetDamage{ get { return damage; } }
    public FireMode GetFireMode { get { return fireMode; } }
    public int GetRange { get { return range; } }
    public float GetFireRate { get { return fireRate; } }
    public int GetCurAmmo { get { return curAmmo; } }

    public void ReduceAmmo()
    {
        curAmmo--;
    }
}
