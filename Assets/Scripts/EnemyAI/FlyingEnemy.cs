using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.VFX;

public class FlyingEnemy : MonoBehaviour
{
    [SerializeField] float health;
    [SerializeField] bool dead;
    bool canattack;
    bool attack;
    
    [SerializeField] NavMeshAgent agent;
    [SerializeField] GameObject Bullet;
    [SerializeField] GameObject Shootpoint;
    private GameObject Player;
    
    // Start is called before the first frame update
    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        
        health = 100;
        canattack = true;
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
        if (dis < 60 && canattack)
        {
            StartCoroutine(attacking());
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
    public void ShotgunHit()
    {
        health -= 10;
        gameObject.GetComponent<VisualEffect>().Play();
        if (health <= 0)
        {
            StartCoroutine(Die());
        }
        

    }
    void SwordHit()
    {
        health -= 50;
        if (health <= 0)
        {

            StartCoroutine(Die());
        }
    }


    private void OnCollisionEnter(Collision collision)
    {
        if (collision.transform.tag == "Sword")
        {
            SwordHit();
        }

    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.tag == "PlayerBullet")
        {
            DeagleHit();
            Destroy(other.gameObject);
        }
    }
    private void OnTriggerStay(Collider other)
    {
        
    }
    private IEnumerator Die()
    {
        gameObject.GetComponent<FlyingEnemy>().enabled = false;
        canattack = false;
        dead = true;
        attack = false;
        gameObject.GetComponent<NavMeshAgent>().enabled = false;
        gameObject.GetComponent<Rigidbody>().useGravity = true;
        gameObject.GetComponent<Rigidbody>().AddExplosionForce(500, new Vector3(Player.transform.position.x - gameObject.transform.position.x * 0.1f, Player.transform.position.y - gameObject.transform.position.y * -0.1f, Player.transform.position.z - gameObject.transform.position.z * 0.1f) ,10);
        
        
        yield return null;
        

    }
    private IEnumerator attacking()
    {
        canattack = false;
        Instantiate(Bullet, Shootpoint.transform.position, Quaternion.identity);
        
        yield return new WaitForSeconds(2);
        canattack = true;
        
    }

}
