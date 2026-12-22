using UnityEngine;

[CreateAssetMenu(fileName = "DifficultConfig", menuName = "Game/Difficult Config")]
public class DifficultConfig : ScriptableObject
{
    [Header("Enemy Base HP")]
    public int DroneInitVal;
    public int ShooterInitVal;
    public int EnemyRedInitVal;
    public int EnemyInitVal;
    public int EnemyPurpleInitVal;

    [Header("HP Scaling")]
    public float k = 0.15f;

    public int CalculateHP(int initVal, int wave)
    {
        return Mathf.RoundToInt(initVal * (1 + k * wave));
    }
}