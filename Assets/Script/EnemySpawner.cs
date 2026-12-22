
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    public WaveTransition waveTransition;
    public TMP_Text waveText;
    public DifficultConfig difficultConfig;

    [Header("Laser Pool")]
    public EnemyLaserPool[] laserPools;

    [Header("Enemy")]
    public GameObject[] enemyPrefab;

    [Header("Path")]
    public GameObject[] pathPrefabs;

    [Header("Wave")]
    public float spawnDelay = 1f;
    public float pathGroupDelay = 5f;

    private int currentWave = 0;
    private int aliveEnemies;

    void Start()
    {
        StartCoroutine(StartWave());
    }

    IEnumerator StartWave()
    {
        while (true)
        {
            currentWave++;

            waveText.text = "Wave: " + currentWave;

            PlayerShoot shooter = FindAnyObjectByType<PlayerShoot>();

            if (currentWave > 1 && shooter != null)
                shooter.NambahDamage();

            PlayerMovement player = FindAnyObjectByType<PlayerMovement>();

            if (currentWave > 1 && player != null)
                player.AddHealthPerWave();

            if (ScoreManager.instance != null)
                ScoreManager.instance.UpdateBestWave(currentWave);

            int enemyCount;

            if (currentWave <= 5)
                enemyCount = Random.Range(3, 6);
            else
                enemyCount = Random.Range(6, 11);

            // Jumlah grup path
            int pathGroupCount = 1;

            if (currentWave >= 11)
                pathGroupCount = 3;
            else if (currentWave >= 6)
                pathGroupCount = 2;

            pathGroupCount = Mathf.Min(
                pathGroupCount, pathPrefabs.Length
            );

            // Pilih path tanpa pengulangan
            List<int> availablePaths = new List<int>();

            for (int i = 0; i < pathPrefabs.Length; i++)
                availablePaths.Add(i);

            int spawnedCount = 0;

            for (int group = 0; group < pathGroupCount; group++)
            {
                int randomIndex = Random.Range(
                    0, availablePaths.Count
                );

                int selectedPath = availablePaths[randomIndex];
                Debug.Log($"Wave {currentWave} | Grup Path {group + 1} | Path: {pathPrefabs[selectedPath].name}");
                availablePaths.RemoveAt(randomIndex);

                int enemiesInGroup = Mathf.CeilToInt(
                    (enemyCount - spawnedCount) /
                    (float)(pathGroupCount - group)
                );

                for (int i = 0; i < enemiesInGroup; i++)
                {
                    int randomEnemy;

                    // Wave 1-2: Drone
                    if (currentWave < 3)
                    {
                        randomEnemy = 0;
                    }
                    // Wave 3-5: Drone dan Shooter wajib muncul
                    else if (currentWave < 6)
                    {
                        if (spawnedCount == 0)
                            randomEnemy = 0;
                        else if (spawnedCount == 1)
                            randomEnemy = 1;
                        else
                            randomEnemy = Random.Range(0, 2);
                    }
                    // Wave 6+: tanpa Drone
                    else
                    {
                        randomEnemy = Random.Range(
                            1, enemyPrefab.Length
                        );
                    }

                    SpawnEnemy(randomEnemy, selectedPath);

                    spawnedCount++;

                    yield return new WaitForSeconds(spawnDelay);
                }

             if (group < pathGroupCount - 1)
                {
                    Debug.Log("Mulai jeda 5 detik...");
                    yield return new WaitForSeconds(pathGroupDelay);
                    Debug.Log("Jeda 5 detik selesai!");
                }
            }

            // Tunggu semua enemy mati
            while (aliveEnemies > 0)
                yield return null;

            yield return new WaitForSeconds(1.5f);

            yield return StartCoroutine(
                waveTransition.PlayTransition(currentWave + 1)
            );
        }
    }

    void SpawnEnemy(int randomEnemy, int selectedPath)
    {
        if (enemyPrefab.Length == 0 ||
            pathPrefabs.Length == 0)
            return;

        if (randomEnemy < 0 ||
            randomEnemy >= enemyPrefab.Length)
            return;

        GameObject pathObject = Instantiate(
            pathPrefabs[selectedPath],
            Vector3.zero,
            Quaternion.identity
        );

        Transform[] selectedPoints =
            new Transform[pathObject.transform.childCount];

        for (int i = 0; i < selectedPoints.Length; i++)
            selectedPoints[i] = pathObject.transform.GetChild(i);

        if (selectedPoints.Length < 2)
        {
            Destroy(pathObject);
            return;
        }

        GameObject enemy = Instantiate(
            enemyPrefab[randomEnemy],
            selectedPoints[0].position,
            Quaternion.identity
        );

        // Laser Pool
        EnemyShoot enemyShooter =
            enemy.GetComponent<EnemyShoot>();

        if (enemyShooter != null &&
            randomEnemy < laserPools.Length &&
            laserPools[randomEnemy] != null)
        {
            enemyShooter.laserPool =
                laserPools[randomEnemy];
        }

        // Enemy Stats
        EnemyStats stats = enemy.GetComponent<EnemyStats>();

        if (stats == null)
        {
            Destroy(enemy);
            Destroy(pathObject);
            return;
        }

        stats.pathPoints = selectedPoints;
        stats.pathObject = pathObject;
        stats.difficultConfig = difficultConfig;

        stats.Initialize(currentWave, this);

        aliveEnemies++;
    }

    public void EnemyDied()
    {
        aliveEnemies = Mathf.Max(0, aliveEnemies - 1);
    }
}
