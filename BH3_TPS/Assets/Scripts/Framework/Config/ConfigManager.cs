using UnityEngine;
using System.Collections;

public class ConfigManager : IGameManager
{
    public GameConfig GlobalGameCfg;

    #region 接口实现
    public void Init()
    {
        var cfgTextAsset = Resources.Load<TextAsset>("gameConfig");
        GlobalGameCfg = JsonUtility.FromJson<GameConfig>(cfgTextAsset.text);//按照GameConfig的格式进行Json转换

        Debug.Log(GlobalGameCfg.m_AssetLoadMode);

    }

    #endregion

}
