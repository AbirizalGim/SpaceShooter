
using System.Collections;
using TMPro;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    public WaveTransition waveTransition;
    public TMP_Text waveText;

    private int currentWave = 0;

    public Transform[] pathPoint;
    public GameObject[] enemyPrefab;
    public Transform spawnPoint;

    public int totalWaves = 5;

    public float spawnDelay = 1f;

    private int aliveEnemies;
    private bool isSpawning;

    private int[] enemyPerWave = { 3, 6, 9, 12, 15 };

    void Start()
    {
        StartCoroutine(StartWave());
    }

    IEnumerator StartWave()
    {
        while (currentWave < totalWaves)
        {
            isSpawning = true;

            int waveIndex = currentWave;
            currentWave++;
            waveText.text="Wave: "+currentWave;
            PlayerShoot shooter=FindAnyObjectByType<PlayerShoot>();
            if(currentWave>1 && shooter != null)
            {
                shooter.NambahDamage();
            }

            PlayerMovement player = FindAnyObjectByType<PlayerMovement>();

            if (currentWave > 1 && player != null)
                {
                    player.AddHealthPerWave();
                }

            ScoreManager.instance.UpdateBestWave(currentWave);

            int enemyCount = enemyPerWave[waveIndex];

            for (int i = 0; i < enemyCount; i++)
            {
                SpawnEnemy();

                yield return new WaitForSeconds(spawnDelay);
            }

            isSpawning = false;

            // Tunggu semua musuh mati
            while (aliveEnemies > 0)
            {
                yield return null;
            }

            if (currentWave < totalWaves)
            {
                yield return new WaitForSeconds(1.5f);

                // Animasi dan countdown
                yield return StartCoroutine(
                   waveTransition.PlayTransition(currentWave + 1)
                );
            }
        }

        // Semua wave selesai
        Debug.Log("ALL WAVES COMPLETED!");
    }

    void SpawnEnemy()
    {
        int randomEnemy = Random.Range(0, enemyPrefab.Length);

        GameObject enemy = Instantiate(
            enemyPrefab[randomEnemy],
            spawnPoint.position,
            spawnPoint.rotation
        );

        EnemyStats stats = enemy.GetComponent<EnemyStats>();

        if (stats == null)
        {
            Destroy(enemy);
            return;
        }

        stats.pathPoints = pathPoint;
        stats.Initialize(currentWave, this);

        aliveEnemies++;
    }

    public void EnemyDied()
    {
        aliveEnemies = Mathf.Max(0, aliveEnemies - 1);
    }
}
