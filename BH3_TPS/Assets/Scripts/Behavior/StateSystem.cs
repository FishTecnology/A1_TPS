using UnityEngine;
using System.Collections;
using System.Collections.Generic;

[System.Serializable]
public class StateSystem //Behavior Graph
{
    [SerializeField]
    private List<State> graph;
    private State curState;

    public State GetCurState { get { return curState; } set { } }

    public void InitFSM()
    {
        if (graph != null && graph.Count != 0)
        {
            curState = graph[0];//默认为第一个
        }
        else
        {
            Debug.Log("No state find in system!");
        }
    }

    public void Tick(State state)
    {
        if (graph.Contains(state))  //检查graph中是否还存在此state
        {
            curState = state;
            curState.OnEnter();
            curState.Tick();
            CheckTransitions(curState);
        }
    }


    public void AddState(State newState)
    {
        if (graph.Contains(newState))
        {
            Debug.Log("the state you want to add already exists!");
            return;
        }
    }

    public void RemoveState(State state)
    {
        if (graph.Contains(state) && state != null)
        {
            graph.Remove(state);
        }
    }

    void CheckTransitions(State state)
    {
        List<Transition> transitions = state.GetTransitions;
        if (transitions != null&&transitions.Count!=0)
        {
            for (int i = 0; i < transitions.Count; i++)
            {
                if ( transitions[i].disable)
                {
                    continue;//跳过
                }
                if (transitions[i].condition.Check())//通过自身逻辑
                {
                    if (transitions[i].targetState != null)//注意：只要有任何一个过渡逻辑通过且有意向的目标逻辑，那么就进行转换
                    {
                        if (graph.Contains(transitions[i].targetState))
                        {
                            state.OnExit();//结束当前状态
                                           //状态机切换到指向状态
                            curState = transitions[i].targetState;
                        }
                        else
                        {
                            Debug.Log("No target state found in curren graph");
                        }
                    }
                    else
                    {
                        Debug.Log("No target state found in :" + state.name);
                    }
                }
            }
        }
        else
        {
            Debug.Log("No transitions found in current state: " + state.name);
        }
    }
}
