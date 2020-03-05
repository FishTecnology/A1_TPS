using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 所有数据都由服务器完成
/// </summary>
public class PlayerHealth : MonoBehaviour
{
   [SerializeField] int StartHP = 100;
     int curHP;
    public int CurHP { get { return curHP; } }
    public bool IsDead { get { return curHP <= 0; } }

    [SerializeField] float invulnerTime = 1f;//连续伤害时的停顿时间

    public AudioClip deathClip;

  
}
