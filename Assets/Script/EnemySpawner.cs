
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    public UpgradeManager upgradeManager;
    public WaveTransition waveTransition;
    public TMP_Text waveText;
    public DifficultConfig difficultConfig;
    public UpgradeUI upgradeUI;

    [Header("Laser Pool")]
    public EnemyLaserPool[] laserPools;

    [Header("Enemy")]
    public GameObject[] enemyPrefab;

    [Header("Path")]
    public GameObject[] pathPrefabs;

    [Header("Wave")]
    public float spawnDelay = 1f;
    public float pathGroupDelay = 5f;

    private int currentWave = 3;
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

            PlayerMovement player =
                FindAnyObjectByType<PlayerMovement>();

            if (currentWave > 1 && player != null)
                player.AddHealthPerWave();

            if (ScoreManager.instance != null)
                ScoreManager.instance.UpdateBestWave(currentWave);

            int enemyCount;

            if (currentWave <= 3)
                enemyCount = Random.Range(3, 5);
            else if (currentWave <= 8)
                enemyCount = Random.Range(5, 8);
            else
                enemyCount = Random.Range(7, 11);

            List<int> composition =
                GenerateEnemyComposition(enemyCount);

            int pathGroupCount = 1;

            if (currentWave >= 11)
                pathGroupCount = 3;
            else if (currentWave >= 6)
                pathGroupCount = 2;

            pathGroupCount = Mathf.Min(
                pathGroupCount,
                pathPrefabs.Length
            );

            List<int> availablePaths = new List<int>();

            for (int i = 0; i < pathPrefabs.Length; i++)
                availablePaths.Add(i);

            int spawnedCount = 0;

            for (int group = 0; group < pathGroupCount; group++)
            {
                int randomIndex = Random.Range(
                    0,
                    availablePaths.Count
                );

                int selectedPath = availablePaths[randomIndex];

                availablePaths.RemoveAt(randomIndex);

                Debug.Log(
                    $"Wave {currentWave} | Grup Path {group + 1} | " +
                    $"{pathPrefabs[selectedPath].name}"
                );

                int enemiesInGroup = Mathf.CeilToInt(
                    (enemyCount - spawnedCount) /
                    (float)(pathGroupCount - group)
                );

                for (int i = 0; i < enemiesInGroup; i++)
                {
                    SpawnEnemy(
                        composition[spawnedCount],
                        selectedPath
                    );

                    spawnedCount++;

                    yield return new WaitForSeconds(spawnDelay);
                }

                if (group < pathGroupCount - 1)
                    yield return new WaitForSeconds(pathGroupDelay);
            }

            while (aliveEnemies > 0)
                yield return null;

            upgradeUI.ShowUpgrades();

            yield return new WaitUntil(
                () => !upgradeUI.upgradePanel.activeSelf
            );

            yield return new WaitForSeconds(1.5f);

            yield return StartCoroutine(
                waveTransition.PlayTransition(currentWave + 1)
            );
        }
    }

    List<int> GenerateEnemyComposition(int enemyCount)
    {
        List<int> availableEnemies = new List<int>();

        if (currentWave <= 3)
        {
            availableEnemies.Add(0); // Drone
        }
        else if (currentWave <= 5)
        {
            availableEnemies.Add(0); // Drone
            availableEnemies.Add(1); // Shooter
        }
        else if (currentWave <= 8)
        {
            availableEnemies.Add(1); // Shooter
            availableEnemies.Add(2); // Red
        }
        else if (currentWave <= 11)
        {
            availableEnemies.Add(2); // Red
            availableEnemies.Add(3); // Yellow
        }
        else if (currentWave <= 15)
        {
            availableEnemies.Add(3); // Yellow
            availableEnemies.Add(4); // Purple
            availableEnemies.Add(0); // Drone
        }
        else
        {
            availableEnemies.Add(1); // Shooter
            availableEnemies.Add(2); // Red
            availableEnemies.Add(3); // Yellow
            availableEnemies.Add(4); // Purple
        }

        List<int> composition = new List<int>();

        for (int i = 0; i < enemyCount; i++)
        {
            int randomIndex = Random.Range(
                0,
                availableEnemies.Count
            );

            composition.Add(availableEnemies[randomIndex]);
        }

        // Acak urutan enemy
        for (int i = 0; i < composition.Count; i++)
        {
            int randomIndex = Random.Range(
                i,
                composition.Count
            );

            int temp = composition[i];
            composition[i] = composition[randomIndex];
            composition[randomIndex] = temp;
        }

        string result = "";

        foreach (int index in composition)
        {
            result += enemyPrefab[index].name + ", ";
        }

        Debug.Log(
            $"Wave {currentWave} | Total: {enemyCount} | Komposisi: {result}"
        );

        return composition;
    }

    void SpawnEnemy(int randomEnemy, int selectedPath)
    {
        if (enemyPrefab.Length == 0 || pathPrefabs.Length == 0)
            return;

        if (randomEnemy < 0 || randomEnemy >= enemyPrefab.Length)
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

        EnemyShoot enemyShooter =
            enemy.GetComponent<EnemyShoot>();

        if (enemyShooter != null &&
            randomEnemy < laserPools.Length &&
            laserPools[randomEnemy] != null)
        {
            enemyShooter.laserPool = laserPools[randomEnemy];
        }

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
