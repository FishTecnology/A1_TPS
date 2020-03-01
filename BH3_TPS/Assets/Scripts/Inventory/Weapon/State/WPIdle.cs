using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Weapon/State/Idle")]
public class WPIdle : State
{
    public override void Tick(GameObject behavior)
    {
        Debug.Log("Idel");
    }
}
