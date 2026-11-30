using UnityEngine;

public class GateButton : MonoBehaviour
{
    [SerializeField] public float health;
    [SerializeField] GameObject gate;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Start()
    {
        health = 30;
    }
    public void DeagleHit()
    {
        health -= 10;
        if (health <= 0 )
        {
            Die();
        }
    }
    void Die()
    {
        gate.SetActive(false);
    }
}

