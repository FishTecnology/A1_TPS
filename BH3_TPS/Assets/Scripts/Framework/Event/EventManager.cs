using UnityEngine;
using System.Collections;
using System;

/// <summary>
/// 事件中心
/// Register于Unreister
/// Scheduler
/// Pool
/// </summary>
public class EventManager : MonoBehaviour
{
	

	#region PublicFunc
	public int RegisterEvent(string eventName,Action<IEventMessage>action)
	{
		//TODO 
		return 0;
	}
	#endregion
}
