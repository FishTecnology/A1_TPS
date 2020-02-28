using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

/// <summary>
/// 所有数值的基类
/// </summary>
[CreateAssetMenu(menuName ="Character/Attr")]
[System.Serializable]
public class Stat:ScriptableObject
{
    public string _name;
    public int baseValue;

    private List<int> modifiers = new List<int>();

    public UnityAction OnStatsChange;
    public int GetValue()
    {
        int finalValue = baseValue;
        modifiers.ForEach(x => finalValue += x);
        //TEST
        if (finalValue!=baseValue)
        {
            OnStatsChange.Invoke();
        }
        return finalValue;
    }

    #region 属性添加
    public void AddModifier(int modifier)
    {
        if (modifier != 0)
            modifiers.Add(modifier);
    }

    public void RemoveModifier(int modifier)
    {
        if (modifier != 0)
            modifiers.Remove(modifier);
    }
    #endregion

    //另外ShooterIO的方法更加人性化

    //public class UpgradeConfig//参照Stat的写法
    //{
    //	private float baseData;
    //	public float upFactor;

    //	public float basePrice;
    //	public float upPriceFactor;

    //	public float maxLevel;
    //}
}
