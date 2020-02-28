using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TimeController : MonoBehaviour
{
	public float slowdownFactor = 0.05f;
	public float slowdownLength = 2f;

	void Update()
	{
		Time.timeScale += (1f / slowdownLength) * Time.unscaledDeltaTime;//确保更新与帧率无关，只与时间有关
																		 //以slowdownLength为2来说，每一秒将固定为timeScale增加0.5个单位
		Time.timeScale = Mathf.Clamp(Time.timeScale, 0f, 1f);//Let the timer between 0-1
//限制在0-1的范围，若注释此句话，你会发现游戏会越来越快:) 直到你重设了这个
	}

	public void DoSlowmotion()
	{
		Time.timeScale = slowdownFactor;
		Time.fixedDeltaTime = Time.timeScale * .02f;
	}
}
