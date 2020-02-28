using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CharacterTest: MonoBehaviour
{
    public WeaponBase weapon;

    public TimeController timeCtr;//Acts like an skill
 
    #region test
    public float moveSpeed = 5;

    Rigidbody rbody;
    #endregion

    void Start()
    {
        rbody = GetComponent<Rigidbody>();
        //InitData TODO Should handle in WeaponBase
          
        if (weapon != null)
        {
            weapon.Init(); //The Character ONLY need to choose  which weapon/skill should be activated
        }
        else
        {
            Debug.Log("未载入武器，检查设置");
        }
    }

    void Update()
    {
        HandleMovement();
        HandleFire();
        HandleSkill();
    }


    #region Just For Test
    public void HandleMovement()
    {
        //if (Input.GetKey(KeyCode.W))
        //{

        //    transform.Translate(0, 0, moveSpeed * 1 * Time.deltaTime);
        //}
        //if (Input.GetKey(KeyCode.S))
        //{
        //    transform.Translate(0, 0, moveSpeed * -1 * Time.deltaTime);
        //}
        //if (Input.GetKey(KeyCode.A))
        //{
        //    transform.Translate( moveSpeed * 1 * Time.deltaTime,0,0);
        //}
        //if (Input.GetKey(KeyCode.D))
        //{
        //    transform.Translate(moveSpeed * -1 * Time.deltaTime,0,0);
        //}

        transform.Translate(new Vector3(Input.GetAxis("Horizontal"), 0, Input.GetAxis("Vertical")) * 0.3f);
    }
    public void HandleFire()
    {
        if (Input.GetMouseButtonDown(0))
        {
            if (weapon)
            {
                weapon.Fire();
            }
        }
    }

    public void HandleSkill()
    {
        if (Input.GetMouseButtonDown(1))
        {
            timeCtr.DoSlowmotion();
        }
    }
    #endregion

}
