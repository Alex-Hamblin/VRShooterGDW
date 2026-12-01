using UnityEngine;

public class GateButton : MonoBehaviour
{
    [SerializeField] public float health;
    [SerializeField] GameObject gate;
    [SerializeField] GameObject Coil;
    [SerializeField] ParticleSystem shock;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Start()
    {
        health = 30;
    }
    public void DeagleHit()
    {
        health -= 10;
        shock.Play();
        if (health <= 0 )
        {
            Die();
        }
    }
    void Die()
    {
        Coil.GetComponent<MeshRenderer>().material.SetColor("_Color", Color.black);
        gameObject.GetComponent<MeshRenderer>().material.SetColor("_Color", Color.black);
        
        gate.SetActive(false);
    }
}

