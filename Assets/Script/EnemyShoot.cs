using UnityEngine;

public class EnemyShoot : MonoBehaviour
{
    private float nextFireTime;

    public float firerate = 7f;
    public GameObject LaserPrefab;
    public Transform firePoint;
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
    if (LaserPrefab == null || firePoint == null)
        return;
    

    GameObject spawned = Instantiate(
        LaserPrefab,
        firePoint.position,
        firePoint.rotation
    );

    EnemyLaser laser = spawned.GetComponent<EnemyLaser>();

    
}
}