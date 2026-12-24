using UnityEngine;

public class PlayerShoot : MonoBehaviour
{
    [Header("Shooting")]
    public Transform firePoint;
    public GameObject LaserPrefab;

    public float firerate = 0.1f;
    private float baseFireRate = 0.2f;
    private float nextFireTime;

    [Header("Damage")]
    public int Damage = 20;
    private int baseDamage = 20;
    public UpgradeData damageUpgrade;

    [Header("Fire Rate Upgrade")]
    public UpgradeData fireRateUpgrade;

    [Header("Upgrade Manager")]
    public UpgradeManager upgradeManager;

    void Start()
    {
        UpdateDamage();
        UpdateFireRate();
    }

    void Update()
    {
        if (Time.time >= nextFireTime)
        {
            Shoot();
        }
    }

    void Shoot()
    {
        GameObject laser = Instantiate(
            LaserPrefab,
            firePoint.position,
            firePoint.rotation
        );

        Laser laserScript = laser.GetComponent<Laser>();

        if (laserScript != null)
        {
            laserScript.damage = Damage;
        }

        nextFireTime = Time.time + firerate;
    }

    public void UpdateDamage()
    {
        int level = upgradeManager.GetUpgradeLevel(damageUpgrade);

        Damage = Mathf.RoundToInt(
            baseDamage * (1f + 0.2f * level)
        );
    }

    public void UpdateFireRate()
{
    int level = upgradeManager.GetUpgradeLevel(fireRateUpgrade);

    firerate = baseFireRate / (1f + 0.02f * level);

    Debug.Log($"Fire Rate Level: {level} | Interval: {firerate}");
}
}