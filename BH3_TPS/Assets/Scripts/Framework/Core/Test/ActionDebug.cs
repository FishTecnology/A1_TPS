using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Test/Debug")]
public class ActionDebug : IAction
{
    public override void Execute(GameObject target)
    {
        throw new System.NotImplementedException();
    }
}
