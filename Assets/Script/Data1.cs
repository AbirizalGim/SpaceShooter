using UnityEngine;

[CreateAssetMenu(fileName = "Enemy", menuName = "Game Data/Enemy")]
public class Enemy : ScriptableObject
{
    public int InitValue;
    public int HealthEnemy;
    public int EnemyDamage;
    public int SkorValue;
}
