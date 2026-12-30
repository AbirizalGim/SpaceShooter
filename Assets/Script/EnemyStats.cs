using System.Collections;
using UnityEngine;

public class EnemyStats : MonoBehaviour
{
    [Header("Enemy Data")]
    public Enemy Data1;
    public DifficultConfig difficultConfig;

    [Header("Movement")]
    public float moveSpeedEnemy = 4f;

    [Header("Path")]
    public Transform[] pathPoints;
    public GameObject pathObject;

    [Header("Death")]
    public GameObject DeathExplosionPrefab;

    [Header("Health")]
    [SerializeField] public float currentHealth;
    public int currentWave;

    [Header("Hit Flash")]
    public float flashDuration = 0.2f;

    private Rigidbody2D rb;
    private EnemySpawner spawner;

    private SpriteRenderer[] spriteRenderers;
    private Coroutine flashCoroutine;

    private int targetPoint = 0;
    private int direction = 1;
    private bool isDead = false;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();

        spriteRenderers = GetComponentsInChildren<SpriteRenderer>();

        foreach (SpriteRenderer sr in spriteRenderers)
        {
            Debug.Log("Renderer: " + sr.gameObject.name +
                      " | Material: " + sr.sharedMaterial.name);
        }
    }

    void FixedUpdate()
    {
        EnemyMovement();
    }

    void EnemyMovement()
    {
        if (isDead || pathPoints == null || pathPoints.Length == 0)
            return;

        Transform target = pathPoints[targetPoint];

        Vector2 newPosition = Vector2.MoveTowards(
            rb.position,
            target.position,
            moveSpeedEnemy * Time.fixedDeltaTime
        );

        rb.MovePosition(newPosition);

        if (Vector2.Distance(rb.position, target.position) < 0.1f)
        {
            targetPoint += direction;

            if (targetPoint >= pathPoints.Length)
            {
                direction = -1;
                targetPoint = pathPoints.Length - 2;
            }
            else if (targetPoint < 0)
            {
                direction = 1;
                targetPoint = 1;
            }
        }
    }

    public void TakeDamage(float damage)
    {
        if (isDead)
            return;

        currentHealth -= damage;

        if (currentHealth <= 0)
        {
            Die();
            return;
        }

        if (flashCoroutine != null)
            StopCoroutine(flashCoroutine);

        flashCoroutine = StartCoroutine(HitFlash());

        Debug.Log(Data1.name + " terkena damage: " + damage +
                  " | HP tersisa: " + currentHealth);
    }

    IEnumerator HitFlash()
    {
        MaterialPropertyBlock block = new MaterialPropertyBlock();

        foreach (SpriteRenderer sr in spriteRenderers)
        {
            sr.GetPropertyBlock(block);
            block.SetFloat("_flashamount", 1f);
            sr.SetPropertyBlock(block);
        }

        yield return new WaitForSeconds(flashDuration);

        foreach (SpriteRenderer sr in spriteRenderers)
        {
            sr.GetPropertyBlock(block);
            block.SetFloat("_flashamount", 0f);
            sr.SetPropertyBlock(block);
        }

        flashCoroutine = null;
    }

    void Die()
    {
        if (isDead)
            return;

        isDead = true;

        if (spawner != null)
            spawner.EnemyDied();

        if (DeathExplosionPrefab != null)
        {
            Instantiate(
                DeathExplosionPrefab,
                transform.position,
                Quaternion.identity
            );
        }

        if (Data1 != null && ScoreManager.instance != null)
        {
            ScoreManager.instance.AddScore(Data1.SkorValue);
        }

        if (pathObject != null)
            Destroy(pathObject);

        Destroy(gameObject);
    }

    public void Initialize(int wave, EnemySpawner owner)
    {
        currentWave = wave;
        spawner = owner;

        currentHealth = difficultConfig.CalculateHP(
            GetInitVal(),
            currentWave
        );

        Debug.Log(
            Data1.name + " | Wave: " + currentWave +
            " | HP: " + currentHealth
        );
    }

    int GetInitVal()
    {
        if (Data1 == null)
        {
            Debug.LogError("Enemy Data belum diisi!");
            return 100;
        }

        return Data1.InitValue;
    }
}