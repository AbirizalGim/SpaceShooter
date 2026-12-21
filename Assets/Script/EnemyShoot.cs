using UnityEngine;

public class EnemyShoot : MonoBehaviour
{
    private float nextFireTime;

    public float firerate = 7f;
    public GameObject LaserPrefab;
    public Transform firePoint;
    public EnemyLaserPool laserPool;
    void Start()
    {
        nextFireTime = Time.time;
    }

    void Update()
    {
        if (Time.time >= nextFireTime)
        {
            Shoot();
            nextFireTime = Time.time + firerate;
        }
    }

 void Shoot()
{
    if (laserPool == null || firePoint == null) return;

    GameObject laser = laserPool.GetLaser();

    if (laser == null) return;

    laser.transform.position = firePoint.position;
    laser.transform.rotation = firePoint.rotation;
}
}