using System.Collections.Generic;
using UnityEngine;

public class EnemyLaserPool : MonoBehaviour
{
    public GameObject LaserPrefab;
    public int poolSize=20;
    private Queue<GameObject> laserpool=new Queue<GameObject>();
    // Start is called once before the first execution of Update aftreer the MonoBehaviour is created
    void Start()
    {
        for(int i = 0; i < poolSize; i++)
        {
            GameObject laser=Instantiate(LaserPrefab, transform);
            laser.SetActive(false);
            laserpool.Enqueue(laser);
        }
    }
   public GameObject GetLaser()
{
    if (laserpool.Count == 0) return null;

    GameObject laser = laserpool.Dequeue();

    EnemyLaser enemyLaser = laser.GetComponent<EnemyLaser>();

    if (enemyLaser != null)
        enemyLaser.SetPool(this);

    laser.SetActive(true);
    return laser;
}
    public void ReturnLaser(GameObject laser)
    {
        laser.SetActive(false);
        laserpool.Enqueue(laser);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
