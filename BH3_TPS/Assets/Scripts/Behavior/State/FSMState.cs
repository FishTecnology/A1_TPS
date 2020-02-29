using System.Collections.Generic;
using UnityEngine;

// 状态切换条件
public enum TransitionEnum
{
    Empty,
    SawPlayer,      // 搜寻到玩家
    LostPlayer,     // 玩家离远了
}

// 几种状态
public enum StateName
{
    Empty,
    Patrol,     // 巡逻
    Chase,      // 追逐
}

// 所有状态继承该基类
public abstract class FSMState:ScriptableObject {

	protected StateName stateId;
    public StateName StateId
    {
        get{ return stateId; }
    }

    protected Dictionary<TransitionEnum, StateName> map = new Dictionary<TransitionEnum, StateName>();

    public FSMSystem system;

    public virtual void OnEnter() { }   // 状态进入前调用
    public virtual void OnExit() { }   // 状态离开前调用
    public abstract void Tick();        // 在该状态时调用

    public void AddTransition(TransitionEnum transition, StateName stateId)
    { /// 添加切换条件 对应的 下一个状态
        if (transition != TransitionEnum.Empty && stateId != StateName.Empty)
        {
            map.Add(transition, stateId);
        }
    }

    public void RemoveTransition(TransitionEnum transition)
    {
        if (map.ContainsKey(transition))
        {
            map.Remove(transition);
        }
    }

    public StateName GetStateId(TransitionEnum transition) 
        // 通过切换条件获取状态
    {
        if (map.ContainsKey(transition))
        {
            return map[transition];
        }
        return StateName.Empty;
    }
}
