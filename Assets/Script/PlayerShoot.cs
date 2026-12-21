using UnityEngine;

public class PlayerShoot : MonoBehaviour
{
    public Transform firePoint;
    private float nextFireTime;
    public GameObject LaserPrefab;
    public float firerate=0.1f;
    public int Damage;
    public int Health;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        nextFireTime=Time.time+firerate;
        nextFireTime=0f;
    }

    // Update is called once per frame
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
public void NambahDamage()
    {
        Damage+=5;
    }
}
