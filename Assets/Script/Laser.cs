using UnityEngine;

public class Laser : MonoBehaviour
{
    public int damage;
    public float speed;
    private Rigidbody2D rb;
    public GameObject impactExplosionPrefab;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb=GetComponent<Rigidbody2D>();
           Destroy(gameObject, 5f);
    }
    void FixedUpdate()
    {
        rb.linearVelocity=Vector2.up*speed;
     

    }
private void OnTriggerEnter2D(Collider2D other)
{
    Vector2 hitPosition = other.ClosestPoint(transform.position);

    if (other.CompareTag("Wall"))
        {
            Destroy(gameObject);
            return;
        }

    EnemyStats enemy = other.GetComponentInParent<EnemyStats>();
    PlayerMovement player = other.GetComponentInParent<PlayerMovement>();

    if (enemy != null)
    {
        enemy.TakeDamage(damage);
    }
    else if (player != null)
    {
        player.TakeDamage(damage);
    }

    if (impactExplosionPrefab != null)
    {
        Instantiate(impactExplosionPrefab, hitPosition, Quaternion.identity);
    }

    Destroy(gameObject);
}
}
