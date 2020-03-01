using UnityEngine;
using System.Collections;

public class MoveToState : FSMState
{
    protected CharaController _controller;
    public override void Tick()
    {
        throw new System.NotImplementedException();
    }

  public  MoveToState(CharaController ctr)
    {
        _controller = ctr;
        
    }

}
