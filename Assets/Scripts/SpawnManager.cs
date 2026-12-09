using System.Collections;
using UnityEngine;

public class SpawnManager : MonoBehaviour
{
    public GameObject enemyPrefab;
    private float spawnRange = 3;
    public int waveNumber = 1;
    public int enemyCount;
    private bool nextWaveSpawn;
    private bool gameOver;
    

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        SpawnEnemyWave(1);
    }

    // Update is called once per frame
    void Update()
    {
        enemyCount = GameObject.FindGameObjectsWithTag("Enemy").Length;
        if (enemyCount == 0 && nextWaveSpawn == false && gameOver == false)
        {
             nextWaveSpawn = true;
             waveNumber++;
             StartCoroutine(WaveCooldownRoutine());
        }
    }

    private Vector3 GenerateSpawnPosition()
    {
        float spawnPosY = Random.Range(-spawnRange, spawnRange);
        Vector3 randomPos = new Vector3( 6, spawnPosY, 0);
        return randomPos;
    }

    IEnumerator WaveCooldownRoutine()
    {
        yield return new WaitForSeconds(2);
        SpawnEnemyWave(1);
    }

    void SpawnEnemyWave(int enemiesToSpawn)
    {
        for (int i = 0;  i < enemiesToSpawn; i++)
        {
            Instantiate(enemyPrefab, GenerateSpawnPosition(), enemyPrefab.transform.rotation);
        }
        nextWaveSpawn = false;
    }

}
