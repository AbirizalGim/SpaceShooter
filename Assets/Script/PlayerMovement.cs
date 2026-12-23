using UnityEngine;
using TMPro;

public class PlayerMovement : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 5f;
    private float baseMoveSpeed = 5f;

    public UpgradeData movementUpgrade;
    public UpgradeManager upgradeManager;

    private Rigidbody2D rb;
    private Vector2 movement;

    [Header("Health")]
    public TMP_Text HealthText;
    public int maxHealth = 200;
    private int currentHealth;

    [Header("Input")]
    private PlayerControls controls;
    private bool isDead;

    [Header("Death")]
    public GameObject DeathExplosionPrefab;

    void Awake()
    {
        controls = new PlayerControls();
    }

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();

        currentHealth = maxHealth;
        HealthText.text = currentHealth + " HP";

        UpdateMoveSpeed();
    }

    void Update()
    {
        if (isDead) return;

        movement = controls.Player.Move.ReadValue<Vector2>().normalized;
    }

    void FixedUpdate()
    {
        if (isDead) return;

        rb.linearVelocity = movement * moveSpeed;
    }

    public void UpdateMoveSpeed()
    {
        int level = upgradeManager.GetUpgradeLevel(movementUpgrade);

        moveSpeed = baseMoveSpeed * (1f + 0.05f * level);
    }

    public void TakeDamage(int damage)
    {
        currentHealth -= damage;
        currentHealth = Mathf.Max(currentHealth, 0);

        HealthText.text = currentHealth + " HP";

        if (currentHealth <= 0)
        {
            isDead = true;
            Die();
        }
    }

    void Die()
    {
        rb.linearVelocity = Vector2.zero;

        if (DeathExplosionPrefab != null)
        {
            Instantiate(
                DeathExplosionPrefab,
                transform.position,
                Quaternion.identity
            );
        }

        ScoreManager.instance.EndGame(false);

        gameObject.SetActive(false);
    }

    void OnEnable()
    {
        controls.Enable();
    }

    void OnDisable()
    {
        controls.Disable();
    }

    public void AddHealthPerWave()
    {
        currentHealth += 15;
        HealthText.text = currentHealth + " HP";
    }
}