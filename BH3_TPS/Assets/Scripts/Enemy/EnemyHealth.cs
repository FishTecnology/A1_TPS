using UnityEngine;
using System.Collections;
using UnityEngine.UI;

public class EnemyHealth : MonoBehaviour
{
    [SerializeField] int StartHP = 100;
    int curHP;

    //Enemy Dead State
    public float sinkSpeed = 2.5f;//TODO Go To Dead State
    public int scoreValue = 10;

    public AudioClip deathClip;
    public AudioClip burnClip;

    public ParticleSystem deathParticles;

    public Slider hpBar;
    Slider hpBarInstance;


    //BOT SP
    public GameObject eyes;

    public bool IsDead { get { return curHP < 0; } }

    bool isBurning = false;
    Color rimColor;
    float rimPower;

    float cutoffValue = 0f;//用于dissolve Shader

    Animator anim;
    AudioSource enemyAudio;
    CapsuleCollider capsuleCollider;
    SkinnedMeshRenderer myRenderer;


    // Use this for initialization
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

    }
}
