using Unity.Mathematics;
using UnityEngine;

public class EnemyStats : MonoBehaviour
{
    public Enemy Data1;
    public float moveSpeedEnemy=4f;
    public GameObject DeathExplosionPrefab;
    private Rigidbody2D rb;
    private EnemySpawner spawner;
   [SerializeField] private int currentHealth;
    public int currentWave;
    public Transform[] pathPoints;
    private int targetPoint=0;
    private int direction=1;
    private bool isDead;
    void Awake()
    {
        rb=GetComponent<Rigidbody2D>();
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is create

    // Update is called once per frame
    void FixedUpdate()
{
    EnemyMovement();
}   
 
 public void TakeDamage(int damage)
{
    if (isDead) return;

    currentHealth -= damage;

    if (currentHealth <= 0)
        Die();
}
    void EnemyMovement()
{
    if (rb == null || pathPoints == null || pathPoints.Length < 2)
        return;

    targetPoint = Mathf.Clamp(targetPoint, 0, pathPoints.Length - 1);

    Vector2 target = pathPoints[targetPoint].position;

    rb.linearVelocity = (target - rb.position).normalized * moveSpeedEnemy;

    if (Vector2.Distance(rb.position, target) < 0.15f)
    {
        targetPoint += direction;

        if (targetPoint >= pathPoints.Length - 1)
        {
            targetPoint = pathPoints.Length - 1;
            direction = -1;
        }
        else if (targetPoint <= 0)
        {
            targetPoint = 0;
            direction = 1;
        }
    }
}
  void Die()
{
    if (isDead) return;

    isDead = true;

    if (spawner != null)
    {
        spawner.EnemyDied();
    }
    if(DeathExplosionPrefab != null)
        {
            Instantiate(DeathExplosionPrefab, transform.root.position, quaternion.identity);
        }

    Destroy(transform.root.gameObject);
    if(ScoreManager.instance !=null&&Data1 != null)
        {
            ScoreManager.instance.AddScore(Data1.SkorValue);
        }
}
 public void Initialize(int wave, EnemySpawner owner)
{
    spawner = owner;
    currentWave = wave;

    if (Data1 == null)
    {
        return;
    }

    currentHealth = Mathf.RoundToInt(
        Data1.InitValue * (1 + 0.15f * currentWave)
    );
}
}
