using UnityEngine;
using System.Collections;

public class DeadState : FSMState
{
    private UnityEngine.GameObject m_target;
    private Rigidbody m_ridgi;
    private Collider m_col;


    public DeadState(UnityEngine.GameObject target)
    {
        m_target = target;
        if (target.GetComponent<Collider>()!=null)
        {
            m_col = target.GetComponent<Collider>();
        }
        else
        {
            Debug.Log("未能从目标上获取所需的Collider组件，本状态失效？");
        }
        
    }

    public override void Tick()
    {
      
        CheckTransition();
    }

   private void CheckTransition()
    {
      
    }

    private void Dead()
    {
        //if (!IsDead)
        //{
        //    IsDead = true;

        //    if (GetComponent<Collider>())
        //    {
        //        GetComponent<Collider>().enabled = false;

        //        if (GetComponent<Rigidbody>())
        //        {
        //            GetComponent<Rigidbody>().isKinematic = true;
        //        }
        //    }

        //    OnDeath();

        //    OnDeathEvent?.Invoke();
        //}
    }
}
