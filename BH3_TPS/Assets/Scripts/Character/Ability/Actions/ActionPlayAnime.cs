using UnityEngine;
using System.Collections;
using System.Collections.Generic;

[CreateAssetMenu(menuName ="Character/Action/Anime")]
public class ActionPlayAnime : IAction
{
    public List<string> _animationParameters;
    public override void Execute(GameObject target)
    {
        if (target.GetComponent<Controller>()!=null)
        {
            Controller ctr = target.GetComponent<Controller>();
            Debug.Log("Will interact with animator");
            //    ctr.
        }
        else
        {
            Debug.Log("Can't find controller!");
        }
    }
}
