
using UnityEngine;
using TMPro;
using System.Collections;

public class PlayerMovement : MonoBehaviour
{
    private GameShake gameShake;
    [Header("Movement")]
    public float moveSpeed = 5f;
    private float baseMoveSpeed = 5f;
    public UpgradeData movementUpgrade;

    [Header("Upgrade Manager")]
    public UpgradeManager upgradeManager;
    public UpgradeData armorUpgrade;
    public UpgradeData invincibilityUpgrade;

    [Header("Shield")]
    public GameObject shieldObject;
    private Animator shieldAnimator;
    private SpriteRenderer shieldSprite;
    private SpriteRenderer playerSprite;

    [Header("Invincibility")]
    public float baseInvincibleDuration = 1.5f;
    public float baseCooldown = 30f;

    private float invincibleTimer;
    private float cooldownTimer;
    private bool isInvincible;
    private bool hasInvincibilityUpgrade;

    [Header("Blink")]
    public float blinkInterval = 0.1f;
    private float blinkTimer;
    private bool spriteVisible = true;

    [Header("Hit Flash")]
    public float flashDuration = 0.2f;
    private MaterialPropertyBlock flashBlock;
    private Coroutine flashCoroutine;

    [Header("Health")]
    public TMP_Text HealthText;
    public int maxHealth = 200;
    private int currentHealth;

    [Header("Input")]
    private PlayerControls controls;
    private Rigidbody2D rb;
    private Vector2 movement;
    private bool isDead;

    [Header("Death")]
    public GameObject DeathExplosionPrefab;

    void Awake()
    {
        controls = new PlayerControls();
    }

    void Start()
    {
        gameShake = Camera.main.GetComponent<GameShake>();
        rb = GetComponent<Rigidbody2D>();
        playerSprite = GetComponent<SpriteRenderer>();

        flashBlock = new MaterialPropertyBlock();

        shieldAnimator = shieldObject.GetComponent<Animator>();
        shieldSprite = shieldObject.GetComponent<SpriteRenderer>();

        shieldObject.SetActive(false);

        currentHealth = maxHealth;
        HealthText.text = currentHealth + " HP";

        UpdateMoveSpeed();
        UpdateInvincibility();
    }

    void Update()
    {
        if (isDead) return;

        movement = controls.Player.Move.ReadValue<Vector2>().normalized;

        HandleInvincibility();
        HandleBlink();
    }

    void FixedUpdate()
    {
        if (isDead) return;

        rb.linearVelocity = movement * moveSpeed;
    }

    // MOVEMENT SPEED
    public void UpdateMoveSpeed()
    {
        int level = upgradeManager.GetUpgradeLevel(movementUpgrade);

        moveSpeed = baseMoveSpeed * (1f + 0.05f * level);

        Debug.Log($"Movement Level: {level} | Speed: {moveSpeed}");
    }

    // ARMOR DAN DAMAGE
    public void TakeDamage(int damage)
    {
        if (isDead) return;

        if (isInvincible)
        {
            Debug.Log("Player kebal! Damage diabaikan.");
            return;
        }

        if (hasInvincibilityUpgrade && cooldownTimer <= 0f)
        {
            ActivateInvincibility();
            Debug.Log("Serangan memicu Invincibility!");
            return;
        }

        int level = upgradeManager.GetUpgradeLevel(armorUpgrade);

        float reduction = level * 0.01f;

        int finalDamage = Mathf.Max(
            1,
            Mathf.RoundToInt(damage * (1f - reduction))
        );

        currentHealth = Mathf.Max(0, currentHealth - finalDamage);
        HealthText.text = currentHealth + " HP";
        if (gameShake != null)
        {
            gameShake.Shake();
        }

        // HIT FLASH
        if (currentHealth > 0)
        {
            if (flashCoroutine != null)
                StopCoroutine(flashCoroutine);

            flashCoroutine = StartCoroutine(HitFlash());
        }

        Debug.Log($"Armor Level: {level}");
        Debug.Log($"Damage Awal: {damage}");
        Debug.Log($"Damage Akhir: {finalDamage}");

        if (currentHealth <= 0)
        {
            isDead = true;
            Die();
        }
    }

    // HIT FLASH SHADER
    IEnumerator HitFlash()
    {
        playerSprite.GetPropertyBlock(flashBlock);

        flashBlock.SetFloat("_flashamount", 1f);
        playerSprite.SetPropertyBlock(flashBlock);

        yield return new WaitForSeconds(flashDuration);

        flashBlock.SetFloat("_flashamount", 0f);
        playerSprite.SetPropertyBlock(flashBlock);

        flashCoroutine = null;
    }

    // INVINCIBILITY UPGRADE
    public void UpdateInvincibility()
    {
        int level = upgradeManager.GetUpgradeLevel(invincibilityUpgrade);

        hasInvincibilityUpgrade = level > 0;

        baseInvincibleDuration = 1.5f + (level * 0.5f);
        baseCooldown = Mathf.Max(1f, 30f - (level * 0.5f));

        shieldObject.SetActive(
            hasInvincibilityUpgrade &&
            !isInvincible &&
            cooldownTimer <= 0f
        );

        if (shieldObject.activeSelf)
        {
            shieldAnimator.Play("IdleShield", 0, 0f);
        }

        Debug.Log(
            $"Invincibility Level: {level} | " +
            $"Duration: {baseInvincibleDuration} | " +
            $"Cooldown: {baseCooldown}"
        );
    }

    // AKTIFKAN EFEK KEBAL
    void ActivateInvincibility()
    {
        isInvincible = true;
        invincibleTimer = baseInvincibleDuration;

        shieldObject.SetActive(true);
        shieldAnimator.SetTrigger("Hit");

        ResetBlink();

        Debug.Log("INVINCIBILITY AKTIF");
    }

    // TIMER KEBAL DAN COOLDOWN
    void HandleInvincibility()
    {
        if (!hasInvincibilityUpgrade) return;

        if (isInvincible)
        {
            invincibleTimer -= Time.deltaTime;

            if (invincibleTimer <= 0f)
            {
                isInvincible = false;
                cooldownTimer = baseCooldown;

                shieldObject.SetActive(false);

                ResetBlink();

                Debug.Log("Invincibility selesai. Cooldown dimulai.");
            }
        }
        else if (cooldownTimer > 0f)
        {
            cooldownTimer -= Time.deltaTime;

            if (cooldownTimer <= 0f)
            {
                cooldownTimer = 0f;

                shieldObject.SetActive(true);
                shieldAnimator.Play("IdleShield", 0, 0f);

                Debug.Log("Cooldown selesai. Shield siap digunakan.");
            }
        }
    }

    // BLINK EFFECT
    void HandleBlink()
    {
        if (!isInvincible) return;

        blinkTimer += Time.deltaTime;

        if (blinkTimer >= blinkInterval)
        {
            blinkTimer = 0f;
            spriteVisible = !spriteVisible;

            playerSprite.enabled = spriteVisible;
            shieldSprite.enabled = spriteVisible;
        }
    }

    void ResetBlink()
    {
        spriteVisible = true;
        blinkTimer = 0f;

        playerSprite.enabled = true;
        shieldSprite.enabled = true;
    }

    // DEATH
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

    // INPUT
    void OnEnable()
    {
        controls.Enable();
    }

    void OnDisable()
    {
        controls.Disable();
    }

    // HEALTH PER WAVE
    public void AddHealthPerWave()
    {
        currentHealth += 15;
        HealthText.text = currentHealth + " HP";
    }
}
