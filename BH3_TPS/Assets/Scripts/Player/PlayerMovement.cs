using UnityEngine;
using System.Collections;

public class PlayerMovement : MonoBehaviour
{
    public float speed = 6f;

    Vector3 movement;
    Animator anim;
    Rigidbody pRib;
    int groundMask;
    float camRayLength = 100f;

    private void Awake()
    {
        groundMask = LayerMask.GetMask(EngineConst.LayerMask.LAYER_GROUND);
        anim = GetComponentInChildren<Animator>();
        pRib = GetComponent<Rigidbody>();
    }
    

    void Update()
    {

    }
    private void FixedUpdate()
    {
        float h = Input.GetAxisRaw(EngineConst.InputName.H_AXIS);
        float v = Input.GetAxisRaw(EngineConst.InputName.V_AXIS);

        Move(h, v);
        Turn();
        Animating(h, v);
    }


    void Move(float h,float v)
    {
        movement.Set(h, 0, v);
        movement = movement.normalized * speed * Time.deltaTime;

        pRib.MovePosition(transform.position + movement);//移动位置
    }

    void Turn()
    {
        Ray camRay = Camera.main.ScreenPointToRay(Input.mousePosition);
        RaycastHit groundHit;
        if (Physics.Raycast(camRay,out groundHit, camRayLength, groundMask))
        {
            Vector3 playerToMouse = groundHit.point - transform.position;
            playerToMouse.y = 0f;

            Quaternion newRotation = Quaternion.LookRotation(playerToMouse);

            pRib.MoveRotation(newRotation);
        }
    }
    void Animating(float h,float v)
    {
        bool walking = h != 0f || v != 0f;
        anim.SetBool(PlayerConst.KinaAnim.IS_RUNNING, walking);
    }


}
