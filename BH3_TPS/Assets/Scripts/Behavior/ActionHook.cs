using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 挂载在Mono上执行Action
/// </summary>
//public class ActionHook : MonoBehaviour
//{
//    public GameObject target;
//    public IAction[] fixedUpdateActions;
//    public IAction[] updateActions;

//    #region Unity Thread
//    public void Update()
//    {
//        ExcuteActions(updateActions);
//    }

//    private void FixedUpdate()
//    {
//        ExcuteActions(fixedUpdateActions);
//    }

//    #endregion

//    public void ExcuteActions(IAction[] acs)
//    {
//        if (acs!=null)
//        {
//            for (int i = 0; i < acs.Length; i++)
//            {
//                acs[i].Execute(target);
//            }
//        }
//    }
//}
