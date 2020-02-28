using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName ="Config/Weapon")]
public class WeaponConfig : ScriptableObject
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

  public  WeaponData wpData;
}
