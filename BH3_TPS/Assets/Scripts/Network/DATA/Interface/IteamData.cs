using UnityEngine;
using System.Collections;

/// <summary>
/// 物品数据
/// </summary>
public abstract class IteamData : IAPData
{
  


    public bool isLock;//开启后，则玩家必须购买解锁后才可使用

    public virtual bool IsUnlock(){return !isLock;//IsBought(); TODO
    }

    public virtual bool CanBuy()
    {
        //TODO
        return true;
    }
}
