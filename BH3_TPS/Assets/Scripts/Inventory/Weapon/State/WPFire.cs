using UnityEngine;
using System.Collections;

[CreateAssetMenu(menuName ="Weapon/State/Fire")]
public class WPFire : State
{
    public AudioClip shootSFX;
    public ParticleSystem shootVFX;

    protected Weapon _wp;

    #region Override
    public override void OnEnter()
    {
        base.OnEnter();
    }
    public override void Tick()
    {
        Shoot(_wp);
    }
    #endregion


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
