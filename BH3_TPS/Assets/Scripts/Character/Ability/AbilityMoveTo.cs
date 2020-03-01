using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

[CreateAssetMenu(menuName ="Character/Ability/MoveTo")]
public class AbilityMoveTo : Ability
{
    Transform target;
    NavMeshAgent agent;
    public override void Tick(GameObject target)
    {
       // Debug.Log(target.name);
    }
    public override void OnEnter(GameObject target)
    {
        base.OnEnter(target);
        // agent = GetComponent<NavMeshAgent>();
    }

    private void FixedUpdate()
    {
        if (target!=null)
        {
            MoveToPoint(target.position);
            FaceTarget();
        }
    }

   
    //========================Event===================
    void OnFocusChanged(Interactables newFocus )
    {
        if (newFocus!=null)
        {
            agent.stoppingDistance = newFocus.radius * .8f;//停在适当位置 感谢U3D提供的stoppingDistance函数
            agent.updateRotation = false;

            target = newFocus.interactionTransform;
        }
        else
        {
            agent.stoppingDistance = 0f;
            agent.updateRotation = false;

            target = null;
        }
    }



    //=========================PUBLIC===================
    public void MoveToPoint(Vector3 targetPos)
    {
        agent.SetDestination(targetPos);
    }

    public void FaceTarget()
    {
      //  Vector3 dir = (target.position - transform.position).normalized;
     //   Quaternion lookRotation = Quaternion.LookRotation(new Vector3(dir.x, 0, dir.z));//绕y轴旋转
//transform.rotation = Quaternion.Slerp(transform.rotation, lookRotation, Time.deltaTime * 5f);

    }


}
