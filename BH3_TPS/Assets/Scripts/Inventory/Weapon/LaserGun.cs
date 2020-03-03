using UnityEngine;
using System.Collections;

public class LaserGun : Weapon, IHeatable
{
    public UnityEngine.GameObject vfx_explosion;


    public void OnOverHeat()
    {
        Debug.Log("武器过热");
    }

   
}
