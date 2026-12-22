
using UnityEngine;

public class EnemyStats : MonoBehaviour
{
    [Header("Enemy Data")]
    public Enemy Data1;
    public float moveSpeedEnemy = 4f;
    public GameObject DeathExplosionPrefab;

    [Header("Path")]
    public Transform[] pathPoints;
    public GameObject pathObject;

    [Header("Wave")]
    public int currentWave;

    private Rigidbody2D rb;
    private EnemySpawner spawner;

    private int currentHealth;
    private int targetPoint = 0;
    private int direction = 1;

    private bool isDead;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void FixedUpdate()
    {
        EnemyMovement();
    }
void EnemyMovement()
{
    if (isDead || rb == null)
        return;

    if (pathPoints == null || pathPoints.Length < 2)
        return;

    Vector2 target = pathPoints[targetPoint].position;

    Vector2 newPosition = Vector2.MoveTowards(
        rb.position,
        target,
        moveSpeedEnemy * Time.fixedDeltaTime
    );

    rb.MovePosition(newPosition);

    if (Vector2.Distance(newPosition, target) <= 0.05f)
    {
        rb.position = target;

        if (targetPoint >= pathPoints.Length - 1)
            direction = -1;
        else if (targetPoint <= 0)
            direction = 1;

        targetPoint += direction;
    }
}

    public void Initialize(int wave, EnemySpawner owner)
    {
        spawner = owner;
        currentWave = wave;

        if (Data1 != null)
        {
            currentHealth = Mathf.RoundToInt(
                Data1.InitValue * (1 + 0.15f * currentWave)
            );
        }
    }

    public void TakeDamage(int damage)
    {
        if (isDead)
            return;

        currentHealth -= damage;

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    void Die()
    {
        if (isDead)
            return;

        isDead = true;

        if (rb != null)
            rb.linearVelocity = Vector2.zero;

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

        if (ScoreManager.instance != null && Data1 != null)
        {
            ScoreManager.instance.AddScore(Data1.SkorValue);
        }

        if (pathObject != null)
            Destroy(pathObject);

        Destroy(gameObject);
    }
}
