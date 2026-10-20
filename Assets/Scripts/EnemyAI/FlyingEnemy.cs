using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.VFX;

public class FlyingEnemy : MonoBehaviour
{
    [SerializeField] float health;
    [SerializeField] bool dead;
   
    bool attack;
    
    [SerializeField] NavMeshAgent agent;

    private GameObject Player;
    
    // Start is called before the first frame update
    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        
        health = 100;
        
        Player = GameObject.FindWithTag("Player");
        attack = false;
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        
        
        float dis = Vector3.Distance(Player.transform.position, gameObject.transform.position);
        if (dis < 100)
        {
            attack = true;
        }
        if (attack)
        {
            agent.SetDestination(Player.transform.position);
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
        attack = false;
        gameObject.GetComponent<NavMeshAgent>().enabled = false;
        gameObject.GetComponent<Rigidbody>().useGravity = true;
        gameObject.GetComponent<Rigidbody>().AddExplosionForce(500, new Vector3(Player.transform.position.x - gameObject.transform.position.x * 0.1f, Player.transform.position.y - gameObject.transform.position.y * -0.1f, Player.transform.position.z - gameObject.transform.position.z * 0.1f) ,10);
        

        yield return null;
        

    }

}
