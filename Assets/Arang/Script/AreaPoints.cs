using System.Collections.Generic;
using UnityEngine;

public class AreaPoints : MonoBehaviour
{
    public static AreaPoints Instance { get; set; }

    public List<Transform> EnemyPatrolPoints;

    void Awake()
    {
        Instance = this;
    }

    public Transform GetRandomEnemyPatrolPoint()
    {
        if (EnemyPatrolPoints == null)
            return null;
        if (EnemyPatrolPoints.Count <= 0)
            return null;

        int randomIndex = Random.Range(0, EnemyPatrolPoints.Count);
        return EnemyPatrolPoints[randomIndex];
    }
}
