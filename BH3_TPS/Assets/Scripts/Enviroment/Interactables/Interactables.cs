using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Interactables : MonoBehaviour
{
    public float radius = 3f;
    public Transform interactionTransform;

    bool isFocus = false;
    Transform ratget;

    bool hasInteracted = false;

    private void Update()
    {
        if (isFocus)
        {

        }
    }
    //==================Event======================



    //===================DEBUG=====================
    private void OnDrawGizmos()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(interactionTransform.position, radius);
    }


    #region ColorOn

    #endregion
}
