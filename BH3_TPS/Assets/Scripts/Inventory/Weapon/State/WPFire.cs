using UnityEngine;
using System.Collections;

[CreateAssetMenu(menuName ="Weapon/State/Fire")]
public class WPFire : State
{
    public AudioClip shootSFX;
    public ParticleSystem shootVFX;
    Weapon weapon;

    protected Weapon _wp;

    #region Override

    #endregion

    public override void Tick(GameObject wp)
    {
        
        Shoot(_wp);
    }
    void Shoot(Weapon wp)
    {
        
        Debug.Log("Fire!");
        PlaySFX();
        PlayVFX();
    }

    void PlaySFX()
    {

    }
    void PlayVFX()
    {

    }


}
