using UnityEngine;
using System.Collections;
using UnityEngine.UI;

public class WaveManager : MonoBehaviour
{
    [System.Serializable]
    public class Wave
    {
        public Entry[] entries;
        [System.Serializable]
        public class Entry
        {
            //要生成的敌人
            public GameObject enemyPrefab;
            public int count;

            public int spawned { get; private set; }
        }
    }

    //TODO Config
    public PlayerHealth playerHealth;
    public float bufferDistance = 200;//确保奖励生成在相机视野之外，我懒得去做更深层的功能了
    public float timeBetweenWaves = 5f;
    public float spawnTime = 3f;
    public int startingWave = 1;
    public int stratingDifficulty = 1;
    public Text wave;    //TODO 取消了吧
    [HideInInspector] public int enemyRemain = 0;




    public Wave[] waves;//这里用数组，快速响应，不针对游戏中添加删除（因为提前确定好了）

    Vector3 spawnPosition = Vector3.zero;
    int waveNumber;//波次
    float timer;
    Wave curWave;
    int spawnedThisWave = 0;
    int totalToSpawnForWave;
    bool shouldSpawn = false;
    int difficulty;



    void Start()
    {
        waveNumber = startingWave > 0 ? startingWave - 1 : 0;
        difficulty = stratingDifficulty;


    }

    // Update is called once per frame
    void Update()
    {

    }


    IEnumerator StartNextWave()
    {
        shouldSpawn = false;//关闭生成
        yield return new WaitForSeconds(timeBetweenWaves);//这个不是realtime，也就是说可以进入全局时空断裂

        if (waveNumber==waves.Length)
        {
            waveNumber = 0;
            difficulty++;
        }
        curWave = waves[waveNumber];

        totalToSpawnForWave = 0;

        foreach (Wave.Entry entry in curWave.entries)
        {
            if (entry.spawned<(entry.count*difficulty))
            {
                //
            }
        }


    }


    void Spawn(Wave.Entry entry)
    {
        timer = 0f;
        if (!playerHealth.IsDead)
        {
            return;
        }
        Vector3 randomPosition = Random.insideUnitSphere * 35;//在中心附近随机生成，感谢U3D提供此功能~
        randomPosition.y = 0;

        UnityEngine.AI.NavMeshHit hit;
        if (!UnityEngine.AI.NavMesh.SamplePosition(randomPosition,out hit,5,1))
        {
            //TODO 
        }
    }
}
