
using System.Collections;
using TMPro;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    public WaveTransition waveTransition;
    public TMP_Text waveText;

    [Header("Laser Pool")]
    public EnemyLaserPool[] laserPools;

    [Header("Enemy")]
    public GameObject[] enemyPrefab;

    [Header("Path")]
    public GameObject[] pathPrefabs;

    [Header("Wave")]
    public float spawnDelay = 1f;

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

            // Satu Path random untuk seluruh enemy dalam wave
            int selectedPath = Random.Range(0, pathPrefabs.Length);

            PlayerShoot shooter = FindAnyObjectByType<PlayerShoot>();

            if (currentWave > 1 && shooter != null)
                shooter.NambahDamage();

            PlayerMovement player = FindAnyObjectByType<PlayerMovement>();

            if (currentWave > 1 && player != null)
                player.AddHealthPerWave();

            if (ScoreManager.instance != null)
                ScoreManager.instance.UpdateBestWave(currentWave);

            int enemyCount = Random.Range(3, 9) + currentWave;

            for (int i = 0; i < enemyCount; i++)
            {
                SpawnEnemy(selectedPath);
                yield return new WaitForSeconds(spawnDelay);
            }

            while (aliveEnemies > 0)
                yield return null;

            yield return new WaitForSeconds(1.5f);

            yield return StartCoroutine(
                waveTransition.PlayTransition(currentWave + 1)
            );
        }
    }

    void SpawnEnemy(int selectedPath)
    {
        if (enemyPrefab.Length == 0 || pathPrefabs.Length == 0)
            return;

        int randomEnemy;

        // Wave 1-2: Drone
        if (currentWave < 3)
        {
            randomEnemy = 0;
        }
        // Wave 3-5: Drone dan Shooter
        else if (currentWave < 6)
        {
            randomEnemy = Random.Range(0, 2);
        }
        // Wave 6+: semua enemy
        else
        {
            randomEnemy = Random.Range(0, enemyPrefab.Length);
        }

        // Membuat Path
        GameObject pathObject = Instantiate(
            pathPrefabs[selectedPath],
            Vector3.zero,
            Quaternion.identity
        );

        Transform[] selectedPoints =
            new Transform[pathObject.transform.childCount];

        for (int i = 0; i < selectedPoints.Length; i++)
        {
            selectedPoints[i] = pathObject.transform.GetChild(i);
        }

        if (selectedPoints.Length < 2)
        {
            Destroy(pathObject);
            return;
        }

        // Spawn enemy tepat di Point 0
        GameObject enemy = Instantiate(
            enemyPrefab[randomEnemy],
            selectedPoints[0].position,
            Quaternion.identity
        );

        // Menghubungkan laser pool
        EnemyShoot enemyShooter = enemy.GetComponent<EnemyShoot>();

        if (enemyShooter != null &&
            randomEnemy < laserPools.Length &&
            laserPools[randomEnemy] != null)
        {
            enemyShooter.laserPool = laserPools[randomEnemy];
        }

        // Menghubungkan path ke enemy
        EnemyStats stats = enemy.GetComponent<EnemyStats>();

        if (stats == null)
        {
            Destroy(enemy);
            Destroy(pathObject);
            return;
        }

        stats.pathPoints = selectedPoints;
        stats.pathObject = pathObject;
        stats.Initialize(currentWave, this);

        aliveEnemies++;
    }

    public void EnemyDied()
    {
        aliveEnemies = Mathf.Max(0, aliveEnemies - 1);
    }
}
