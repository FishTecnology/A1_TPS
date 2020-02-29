using UnityEngine;
using System.Collections;

/// <summary>
/// 游戏内购道具信息
/// </summary>
public class IAPData :ScriptableObject
{
    [SerializeField] string Name;
    [SerializeField] int id;
    [SerializeField] int buyPrice;
    [SerializeField] float discountPercent;//折扣百分比（方便策划书写，小数交给程序处理，并不是特别的麻烦）
    [SerializeField] int sellPrice;

    //TODO IsBought();
}
