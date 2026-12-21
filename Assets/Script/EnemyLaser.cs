
using UnityEngine;

public class EnemyLaser : MonoBehaviour
{
    private Rigidbody2D rb;

    public float speed = 5f;
    public int damage;
    public GameObject impactExplosionPrefab;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        Destroy(gameObject, 5f);
    }

    void FixedUpdate()
    {
        rb.linearVelocity = Vector2.down * speed;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        PlayerMovement player =
            other.GetComponentInParent<PlayerMovement>();

            if (other.CompareTag("Wall"))
                {
                    Destroy(gameObject);
                     return;
                }

        if (player == null) return;

        Vector2 hitPosition = other.ClosestPoint(transform.position);

        player.TakeDamage(damage);

        if (impactExplosionPrefab != null)
        {
            Instantiate(impactExplosionPrefab,hitPosition,Quaternion.identity); 
        }

        Destroy(gameObject);
    }
}
