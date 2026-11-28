using UnityEngine;

public class GateButton : MonoBehaviour
{
    [SerializeField] float health;
    [SerializeField] GameObject gate;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Start()
    {
        health = 30;
    }
    public void DeagleHit()
    {
        health -= 10;
        if (health - 10 <= 0 )
        {
            Die();
        }
    }
    void Die()
    {
        gate.SetActive(false);
    }
}

