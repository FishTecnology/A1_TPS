using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 角色切换
/// </summary>
public class PlayerHandler : MonoBehaviour
{
    [SerializeField]
    List<PlayerController> _squad;

    int _curCharaIndex = 0;


    /// <summary>
    /// TODO 检查角色是否就绪
    /// </summary>
    /// <returns></returns>
    public bool IsCharaReady()
    {       
        //HP>0
        return true;
    }

    /// <summary>
    /// 切换角色
    /// Trigger：玩家主动点击 场上角色已死
    /// </summary>
    public void ChangeNextChara()
    {
        Debug.Log("TODO 切换角色！");
        _curCharaIndex++;
        if (_curCharaIndex+1>_squad.Count)
        {
            _curCharaIndex = 0;
        }
    }


    public void ChangeChara(UnityEngine.GameObject chara)
    {
        if (chara==null)
        {
            return;
        }
    }

    #region CallBack
    /// <summary>
    /// 检查QTE是否成熟
    /// </summary>
    public void OnQTEActive()
    {
        //Listener池中注册各角色的技能
        Debug.Log("QTE DETECTED!");
        //TODO 高亮Listener所在角色的UI面板
    }
    #endregion
}
