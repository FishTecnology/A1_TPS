using UnityEngine;
using System.Collections;

public class NPCController : MonoBehaviour {//WPController/Weapon

    private FSMSystem system;

    public Transform[] wayPoints;

    private UnityEngine.GameObject player;

	// Use this for initialization
	void Start () {
        player = UnityEngine.GameObject.FindGameObjectWithTag("Player");

	    InitFSM();
	}
    void Update()
    {
        system.CurrentState.Tick();
    }
    void InitFSM()
    {
        system = new FSMSystem();
        //将值分发各个State
        PatrolState patrolState = new PatrolState(wayPoints, gameObject, player);
        ChaseState chaseState = new ChaseState(gameObject, player);

        // 注册切换条件 对应的 状态
        patrolState.AddTransition(TransitionEnum.SawPlayer, StateName.Chase);
        chaseState.AddTransition(TransitionEnum.LostPlayer, StateName.Patrol);

        system.AddState(patrolState);
        system.AddState(chaseState);

        system.UpdateState(StateName.Patrol);
    }

 
}
