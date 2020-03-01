using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 角色状态基类
/// </summary>
public abstract class Ability : State//和State类似，只不过含参数
{
    protected CharaController chara;
    protected Locomotion loco;
    protected CharacterStats charaStats;
    protected CharacterAniamtor charaAnim;
    #region Override
    //public override void OnEnter(GameObject behavior)
    //{
    //    base.OnEnter(behavior);
    //    Init();

    //}
    public override void OnEnter(GameObject target)
    {
        base.OnEnter(target);
        FetchComponents(target);
        Debug.Log(chara.name);

    }
    public override void Tick(GameObject target)
    {
       
    }
    #endregion

    //=====Transitions===============
    //Original:Bypass Dic

   protected virtual void FetchComponents(GameObject target)
    {
        if (target.TryGetComponent<CharaController>(out CharaController ca))//GameObject.GetComponent相比，一个最大的区别是，当请求的Component不存在时，此方法不会在编辑器中分配内存。下面的屏幕截图是使用TryGetComponent测试的结果。
        {
            chara = ca;//https://www.cnblogs.com/murongxiaopifu/archive/2019/10/18/11697201.html
            loco = ca.GetLocomotion;
            charaStats = ca.GetStats;
            charaAnim = ca.GetAniamtor;
        }
        else
        {
            Debug.Log("Fetch failed,Can't find CharacterController in: " + target.name);
        }
    }



    //======================Actions Getnecessary Components==================

    protected virtual void InitAnimator()
    {

    }
    protected  void InitComponents()
    {
       
    }
    //=================AC  SFX=================

   

}
