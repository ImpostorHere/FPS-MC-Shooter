using UnityEngine;

public class HitboxChecker : MonoBehaviour
{
    public float startHp = 100;
    public float currentHp;


    void Start()
    {
        currentHp = startHp;
    }

    public void RemoveHp(float value)
    {
        currentHp -= value;
    }

    public void AddHp(float value)
    {
        currentHp += value;
    }
}
