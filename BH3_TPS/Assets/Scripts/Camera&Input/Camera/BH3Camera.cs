using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BH3Camera : MonoBehaviour
{
    public Transform player;
    public float offset;

    public Vector3 shakeDir = Vector3.one * 0.02f;

    public float shakeTime = 0.02f;

    public float rotateSpeed = 1f;

    private float currentTime = 0.0f;
    private float totalTime = 0.0f;

    public MobileSwipeArea touchPad;

    private bool isPadTouch = false;
    private void Start()
    {
        InputManager.useMobileInputOnNonMobile = true;
        //TODO 扩展InputManager
        //InputManager.GetTouchPad("MainTouchPad")

    }
    private void Update()
    {
        if (touchPad.IsDragging)
        {
            float xDelta = InputManager.GetAxis("Horizontal", false);
            float yDelta = InputManager.GetAxis("Vertical", false);

            transform.Rotate(Vector3.up, xDelta * rotateSpeed, Space.World);
            transform.Rotate(transform.right, yDelta * rotateSpeed, Space.World);
        }
        else
        {
            //PlayerController
        }
    }
}
