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
    [SerializeField] private int currentHealth;
    public int currentWave;

    private Rigidbody2D rb;
    private EnemySpawner spawner;

    private int targetPoint = 0;
    private int direction = 1;
    private bool isDead;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    public void Initialize(int wave, EnemySpawner owner)
    {
        spawner = owner;
        currentWave = wave;

        if (difficultConfig == null || Data1 == null)
        {
            Debug.LogError("DifficultyConfig atau Data1 belum diatur!");
            return;
        }

        currentHealth = difficultConfig.CalculateHP(
            GetInitVal(), currentWave
        );
    }

    int GetInitVal()
    {
        switch (Data1.name)
        {
            case "Drone":
                return difficultConfig.DroneInitVal;

            case "Shooter":
                return difficultConfig.ShooterInitVal;

            case "Enemy1":
                return difficultConfig.EnemyRedInitVal;

            case "Enemy2":
                return difficultConfig.EnemyInitVal;

            case "Enemy3":
                return difficultConfig.EnemyPurpleInitVal;

            default:
                Debug.LogError("Enemy tidak terdaftar: " + Data1.name);
                return 0;
        }
    }

    void FixedUpdate()
    {
        EnemyMovement();
    }

    void EnemyMovement()
    {
        if (isDead || rb == null) return;
        if (pathPoints == null || pathPoints.Length < 2) return;

        Vector2 target = pathPoints[targetPoint].position;

        Vector2 newPosition = Vector2.MoveTowards(
            rb.position,
            target,
            moveSpeedEnemy * Time.fixedDeltaTime
        );

        rb.MovePosition(newPosition);

        if (Vector2.Distance(newPosition, target) <= 0.05f)
        {
            if (targetPoint >= pathPoints.Length - 1)
                direction = -1;
            else if (targetPoint <= 0)
                direction = 1;

            targetPoint += direction;
        }
    }

    public void TakeDamage(int damage)
    {
        if (isDead) return;

        currentHealth -= damage;

        if (currentHealth <= 0)
            Die();
    }

    void Die()
    {
        if (isDead) return;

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

        if (ScoreManager.instance != null && Data1 != null)
            ScoreManager.instance.AddScore(Data1.SkorValue);

        if (pathObject != null)
            Destroy(pathObject);

        Destroy(gameObject);
    }
}