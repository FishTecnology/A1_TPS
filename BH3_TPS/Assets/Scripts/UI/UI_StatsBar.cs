using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;





/// <summary>
/// 玩家数值面板
/// </summary>
public class UI_StatsBar : UI_Base
{
    #region 草稿
    //public enum SliderType
    //{
    //    HP,
    //    SP,
    //Overheat,
    //Skill,
    //}

    //public struct StatsBar
    //{
    //    SliderType sliderType;
    //    Slider slider;
    //}


    //[SerializeField]
    //public List<StatsBar> m_StatsBars;



    //==========================PUBLIC=========================

    //public void OnAddSliderValue(SliderType sliderType ,Slider slider)
    //{

    //}
    #endregion



    [SerializeField]
    private Slider m_HPSlider;
    [SerializeField]
    private Slider m_SPSlider;
    [SerializeField]
    private Slider m_OverhitSlider;

    public void OnUpdateHPSlider(float dmgValue)//TODO 这里是0-1取值，且应该有数值验证（不被篡改），数值计算前必先验证合法性
    {

            m_HPSlider.value += dmgValue;

    }

}
