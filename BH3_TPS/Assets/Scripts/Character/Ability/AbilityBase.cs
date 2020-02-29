using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 角色技能基类
/// </summary>
[CreateAssetMenu(menuName ="Character/Ability")]
public class AbilityBase : State
    //FSMState
{
   protected Controller m_Controller;
    //==============Get=========


    //===============Config===========
    public AudioClip AbilityStart;
    public AudioClip AbilityInProgress;
    public AudioClip AbilityStop;



    #region Override
    public override void OnEnter()
    {
        base.OnEnter();
        Init();
        InitAnimator();
        InitStats();
    }
    public override void Tick()
    {
      
    }
    #endregion



    //======================Actions Getnecessary Components==================
    protected virtual void Init()
    {
        if (m_Controller==null)
        {
            m_Controller = m_Controller.GetController;
        }
    }
    protected virtual void InitAnimator()
    {

    }
    protected virtual void InitStats()
    {

    }
    //=================AC  SFX=================



}
