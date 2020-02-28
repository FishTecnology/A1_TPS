using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 角色技能基类
/// </summary>
[CreateAssetMenu(menuName ="Character/Ability")]
public class AbilityBase : FSMState
    //FSMState
{
    //SFX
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
        throw new System.NotImplementedException();
    }
    #endregion



    //======================Actions==================
    protected virtual void Init()
    {

    }
    protected virtual void InitAnimator()
    {

    }
    protected virtual void InitStats()
    {

    }


    //=================AC  SFX=================



}
