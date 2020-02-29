using UnityEngine;
public class PatrolState : FSMState {

    private int wayPointIndex;
    private Transform[] wayPoints;
    private UnityEngine.GameObject thisGo;
    private Rigidbody thisRigidBody;
    private UnityEngine.GameObject player;

    public PatrolState(Transform[] points, UnityEngine.GameObject thisGo, UnityEngine.GameObject player)//每一个State都是精心构建的~
    {
        stateId = StateName.Patrol;
        wayPoints = points;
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
        PatrolMove();
        CheckTransition();
    }

    private void PatrolMove()
    {
        thisRigidBody.velocity = thisGo.transform.forward * 3;
        Vector3 targetVec = wayPoints[wayPointIndex].position;
        targetVec.y = this.thisGo.transform.position.y;
        thisGo.transform.LookAt(targetVec);
        if (Vector3.Distance(targetVec, thisGo.transform.position) < 1)
        {
            wayPointIndex++;
            wayPointIndex %= wayPoints.Length;
        }
    }

    private void CheckTransition()
    {
        if (Vector3.Distance(thisGo.transform.position, player.transform.position) < 3)
        {
            system.PerformTransition(TransitionEnum.SawPlayer);
        }
    }
}
