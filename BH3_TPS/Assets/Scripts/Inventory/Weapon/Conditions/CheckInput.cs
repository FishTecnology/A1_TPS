using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName ="State/Condition/Input")]
public class CheckInput : ICondition
{
    public KeyCode keycode;//Check Fire Button Press
    public override bool Check()
    {
        if (Input.GetKeyDown(keycode))
        {
            return true;
        }
        return false;
    }
}
