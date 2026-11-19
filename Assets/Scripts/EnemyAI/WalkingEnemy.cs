using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.VFX;

public class WalkingEnemy : MonoBehaviour
{
    [SerializeField] float health;
    [SerializeField] bool dead;
    [SerializeField] float opacity;
    bool attack;
    [SerializeField] float dissapearSpeed;
    [SerializeField] NavMeshAgent agent;
    [SerializeField] public ParticleSystem hit;

    private GameObject Player;

    [SerializeField] bool inRange;
    
    // Start is called before the first frame update
    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        opacity = 1f;
        health = 200;
        dissapearSpeed = 0.05f;
        Player = GameObject.FindWithTag("Player");
        attack = false;
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        
        gameObject.GetComponent<MeshRenderer>().material.SetFloat("_alpha",opacity);
        float dis = Vector3.Distance(Player.transform.position, gameObject.transform.position);
        if (dis < 100)
        {
            attack = true;
        }
        if (attack)
        {
            agent.SetDestination(Player.transform.position);
        }
        
        if (dead)
        {
            var material = gameObject.GetComponent<MeshRenderer>().material;
            material.SetColor("_Emission", Color.red);
            opacity -= dissapearSpeed;
        }
        if (attack && dis < 3)
        {
            inRange = true;

        }
        if (inRange)
        {

            StartCoroutine(Attack());
        }
    }
    public void DeagleHit()
    {
        health -= 50;
        hit.Play();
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
    IEnumerator Attack()
    {
        inRange = false;
        gameObject.GetComponent<Animator>().Play("Attack");
        yield return null;
        
    }

}
