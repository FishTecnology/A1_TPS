using UnityEngine;
using System.Collections;

[CreateAssetMenu(menuName ="Character/Action/SFX")]
public class ActionPlaySFX : IAction
{
    public AudioClip sfx;
    public override void Execute(GameObject target)
    {
        if (target.GetComponent<AudioSource>()!=null)
        {
            AudioSource targetAu = target.GetComponent<AudioSource>();
            targetAu.PlayOneShot(sfx);
        }
        else
        {
            target.AddComponent<AudioSource>();
        }
    }

}
