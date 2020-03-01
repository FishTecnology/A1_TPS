using UnityEngine;
using System.Collections;
using System.Collections.Generic;

[System.Serializable]
public class StateSystem //Behavior Graph
{
   public List<State> graph;//不可能为每种状态机单独构建出一套系统啊// [SerializeField] private

    private State curState;
    public State GetCurState { get { return curState; } set { } }

    public void InitFSM(GameObject target)
    {
       
        if (graph.Count== 0)//graph != null &&
        {
            Debug.Log("No state find in system: " + graph.Count);
        }
        else//Size不为0，判断内部是否写入
        {
            for (int i = 0; i < graph.Count; i++)
            {
                if (graph[i] == null)
                {
                    Debug.Log("No state find in Graph");
                }
                curState = graph[0];//默认为第一个
                curState.OnEnter(target);
            }
        }

    }

    public void Tick(GameObject target, State state) //检查graph中是否还存在此state
    {
        if (graph.Contains(state)) 
        {
            curState = state;      
            curState.Tick(target);
            CheckTransitions(target,curState);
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

    void CheckTransitions(GameObject behavior, State state)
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
                            state.OnExit(behavior);//结束当前状态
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
