using UnityEngine;
using System.Collections;

public class MoveToState : FSMState
{
    protected Controller _controller;
    public override void Tick()
    {
        throw new System.NotImplementedException();
    }

  public  MoveToState(Controller ctr)
    {
        _controller = ctr;
        
    }

}
