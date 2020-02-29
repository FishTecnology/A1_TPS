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


public abstract class State : ScriptableObject
{
    //  public int idCount;
    [SerializeField]
    List<Transition> transitions = new List<Transition>();

    public List<Transition> GetTransitions { get { return transitions; } }

    #region Override
    public virtual void OnEnter() { }
    public virtual void OnExit() { }
    public abstract void Tick();
    public virtual void FixedTick() { }
    #endregion
  
    //=====Transitions===============
    //Original:Bypass Dic

}
