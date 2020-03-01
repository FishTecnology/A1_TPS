using System.Collections;
using System.Collections.Generic;
using UnityEngine;
[CreateAssetMenu(menuName = "Weapon/State/Reload")]
public class WPReload : State
{
    public override void Tick(GameObject behavior)
    {
        Debug.Log("Reloading");
    }
}
