using UnityEngine;

public class EnemyLaser : MonoBehaviour
{
    private Rigidbody2D rb;
    private EnemyLaserPool laserPool;

    public float speed = 5f;
    public int damage;
    public GameObject impactExplosionPrefab;

    private float timer;
    private bool isReturning;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    public void SetPool(EnemyLaserPool pool)
    {
        laserPool = pool;
    }

    void OnEnable()
    {
        timer = 0f;
        isReturning = false;
        rb.linearVelocity = Vector2.zero;
    }

    void Update()
    {
        timer += Time.deltaTime;

        if (timer >= 5f)
            ReturnToPool();
    }

    void FixedUpdate()
    {
        rb.linearVelocity = Vector2.down * speed;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (isReturning) return;

        if (other.CompareTag("Wall"))
        {
            ReturnToPool();
            return;
        }

        PlayerMovement player = other.GetComponentInParent<PlayerMovement>();

        if (player == null) return;

        Vector2 hitPosition = other.ClosestPoint(transform.position);

        player.TakeDamage(damage);

        if (impactExplosionPrefab != null)
            Instantiate(impactExplosionPrefab, hitPosition, Quaternion.identity);

        ReturnToPool();
    }

    void ReturnToPool()
    {
        if (isReturning) return;

        isReturning = true;
        rb.linearVelocity = Vector2.zero;

        laserPool.ReturnLaser(gameObject);
    }
}