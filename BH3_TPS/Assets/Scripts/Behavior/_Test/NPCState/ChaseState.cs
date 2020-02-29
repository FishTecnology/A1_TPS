using UnityEngine;
using System.Collections;

public class ChaseState : FSMState {

    private UnityEngine.GameObject thisGo;
    private Rigidbody thisRigidBody;
    private UnityEngine.GameObject player;

    public ChaseState(UnityEngine.GameObject thisGo, UnityEngine.GameObject player)
    {
        stateId = StateName.Chase;
        this.thisGo = thisGo;
        thisRigidBody = thisGo.GetComponent<Rigidbody>();
        this.player = player;
    }

    public override void OnEnter()
    {
        Debug.Log("DoBeforeEnter");
    }

    public override void Tick()
    {
        ChaseMove();
        CheckTransition();
    }

    private void ChaseMove()
    {
        thisRigidBody.velocity = thisGo.transform.forward * 5;
        Transform targetTrans = player.transform;
        Vector3 targeVec = targetTrans.position;
        targeVec.y = thisGo.transform.position.y;
        thisGo.transform.LookAt(targeVec);
    }

    private void CheckTransition()
    {
        if (Vector3.Distance(thisGo.transform.position, player.transform.position) > 8)
        {
            system.PerformTransition(TransitionEnum.LostPlayer);
        }
        //TODO Dead

        //TODO 麻痹、冻结
    }
}
