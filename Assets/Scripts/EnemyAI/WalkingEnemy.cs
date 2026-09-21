using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.VFX;

public class WalkingEnemy : MonoBehaviour
{
    [SerializeField] float health;
    [SerializeField] bool dead;
    [SerializeField] float opacity;

    [SerializeField] float dissapearSpeed;
    
    // Start is called before the first frame update
    void Start()
    {
        opacity = 1f;
        health = 100;
        dissapearSpeed = 0.05f;
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        gameObject.GetComponent<MeshRenderer>().material.SetFloat("_alpha",opacity);
        

        if (dead)
        {
            var material = gameObject.GetComponent<MeshRenderer>().material;
            material.SetColor("_Emission", Color.red);
            opacity -= dissapearSpeed;
        }
    }
    public void DeagleHit()
    {
        health -= 50;
        gameObject.GetComponent<VisualEffect>().Play();
        if (health <= 0)
        {
            StartCoroutine(Die());
        }

    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.transform.tag == "Sword")
        {
            health -= 100;
            StartCoroutine(Die());
        }
    }
    private IEnumerator Die()
    {
        
        
        dead = true;
        
        gameObject.GetComponent<CapsuleCollider>().enabled = false;
        gameObject.GetComponent<Rigidbody>().useGravity = false;
        yield return new WaitForSeconds(1);
        gameObject.SetActive(false);

    }

}
