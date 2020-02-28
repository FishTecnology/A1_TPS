using UnityEngine;
using System.Collections;
using UnityEngine.Events;

//[System.Serializable]
//public class UnityFloatEvent : UnityEvent<float> { };

//其实针对泛型的扩展就行，这个脚本的存在意义不大？

//so on

/// <summary>
/// 事件消息接口
/// </summary>
public interface IEventMessage{
    void OnRecycle();
    void ReleaseSelf();
}

//然后是对事件的扩展
//Opsive中的就放弃了
