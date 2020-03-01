using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public abstract class ICondition : ScriptableObject
{
    public string des;
    public abstract bool Check();
//public virtual bool Check(UnityEngine.GameObject target) { return this.Check(); }
//public virtual bool Check(UnityEngine.GameObject target, params object[] parameters) { return this.Check(target); }
}

[System.Serializable]
public class Transition
{
    //public int id;/// 执行编号 从0开始
    public ICondition condition;
    public State targetState;
    public bool disable;
}

/// <summary>
/// 状态基类
/// </summary>
public abstract class State : ScriptableObject
{
    //  public int idCount;
    [SerializeField]
    List<Transition> transitions = new List<Transition>();

    public List<Transition> GetTransitions { get { return transitions; } }

    #region Override
    public virtual void OnEnter(GameObject target) { }
    public virtual void OnExit(GameObject target) { }
    public abstract void Tick(GameObject target);
    public virtual void FixedTick(GameObject target) { }

    #region Override
    //public override void OnEnter(Weapon weapon)
    //{
    //    base.OnEnter(weapon);
    //}
    #endregion
    #endregion
    //=====Transitions===============
    //Original:Bypass Dic
}