//using UnityEngine;
//using System.Collections;

//[CreateAssetMenu(menuName ="Weapon/State/Fire")]
//public class WPFire : State
//{
//    public AudioClip shootSFX;
//    public ParticleSystem[] shootVFX;

//    protected Weapon _wp;
    
//    bool canFire;
//    float fireDuration;
//    #region Override

//    public override void OnEnter(GameObject target)
//    {
//        base.OnEnter(target);
//        if (target.TryGetComponent(out Weapon wp))
//        {
//            _wp = wp;
//        }
//    }

//    public override void Tick(GameObject wp)
//    {
//        if (Input.GetMouseButton(0))
//        {
//            canFire = true;
//        }

//        if (canFire)
//        {
//            fireDuration += Time.deltaTime;
//            if (fireDuration>_wp.wpData.GetFireRate)
//            {
               
//                bullets--;
//            }
//            else
//            {
//                anim.SetBool("Reload", true);
//                StartCoroutine("CloseReload");
//            }
//            fireDuration = 0;
//            canFire = false;//
//            }
//        }
//        }

//        Shoot(_wp);
//    }
//    #endregion
//    void Shoot(Weapon wp)
//    {
        
//        Debug.Log("Fire!");
//        PlaySFX();
//        PlayVFX();
//    }

//    void PlaySFX()
//    {

//    }
//    void PlayVFX(Weapon wp)
//    {
//        shootVFX = wp.GetComponentsInChildren<ParticleSystem>();//这里强调一下武器要在下面
//     if (_wp.wpData.GetCurAmmo > 0)
//    {
//        foreach (ParticleSystem ps in shootVFX)
//        {
//            ps.Emit(1);
//        }
//    }


//}
