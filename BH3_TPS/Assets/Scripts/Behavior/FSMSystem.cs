using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class FSMSystem {

    //通过字典维系本身结构
    private Dictionary<StateName, FSMState> stateDict;     // 存储每个状态对象

    private FSMState currentState;      // 当前状态
    public FSMState CurrentState
    {
        get{ return currentState; }
    }

    public FSMSystem() //在多状态切换下 需要手动添加大量状态机
    {
        stateDict = new Dictionary<StateName, FSMState>();
    }

    /// <summary>
    /// 添加状态到FSM中
    /// </summary>
    /// <param name="state">State.</param>
    public void AddState(FSMState state)
    {
        if (state != null && !stateDict.ContainsKey(state.StateId))
        {
            state.system = this;
            stateDict.Add(state.StateId, state);
        }
    }

    /// <summary>
    /// 移除状态到FSM中
    /// </summary>
    /// <param name="stateId">State identifier.</param>
    public void RemoveState(StateName stateId)
    {
        if (stateDict.ContainsKey(stateId)) 
        {
            stateDict.Remove(stateId);
        }
    }

    /// <summary>
    /// 执行切换下一个状态
    /// </summary>
    /// <param name="transition">Transition.</param>
    public void PerformTransition(TransitionEnum transition)
    {
        if (currentState != null)
        {
            StateName nextStateId = currentState.GetStateId(transition);
            if (nextStateId != StateName.Empty)
            {
                FSMState state;
                stateDict.TryGetValue(nextStateId, out state);
                currentState.OnExit();
                currentState = state;
                state.OnEnter();
            }
        }
    }

    /// <summary>
    /// 默认执行的状态
    /// </summary>
    /// <param name="stateId">State identifier.</param>
    public void UpdateState(StateName stateId)
    {
        FSMState state;
        if (stateDict.TryGetValue(stateId, out state))
        {
            state.OnEnter();
            currentState = state;
        }
    }
}
