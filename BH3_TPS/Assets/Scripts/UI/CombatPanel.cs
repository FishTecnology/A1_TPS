using UnityEngine;

using UnityEngine.UI;

public class CombatPanel : MonoBehaviour
{
    [SerializeField] float hpBarRespondTime = 1f;//血条在此秒结束后更新

    public Slider HPSlider;

    public Image damageImage;
    public float flashSpeed = 5f;
    public Color flashColor = new Color(1f, 0f, 0f, 0.1f);//Red


}
