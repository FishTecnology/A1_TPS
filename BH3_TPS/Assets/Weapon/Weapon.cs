using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Weapon : MonoBehaviour
{
 public   WeaponConfig wpConfig;
 public StateSystem wpFSM = new StateSystem();

    //======Property=========


    //==========Call Back==============


    //============FSM============
    public void Awake()
    {
        wpFSM.InitFSM();
    }
    public void Update()
    {
        wpFSM.Tick(wpFSM.GetCurState);
        
    }



}
