using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.VFX;

public class BossEnemy : MonoBehaviour
{
    [SerializeField] float health;
    [SerializeField] GameObject Player;
    [SerializeField] bool attack;
    [SerializeField] bool canattack;
    [SerializeField] GameObject Bullet;
    [SerializeField] GameObject Shootpoint;

    [SerializeField] NavMeshAgent agent;
    
    // Start is called before the first frame update
    void Start()
    {
        attack = true;
        canattack = true;
        health = 2000;
        agent = GetComponent<NavMeshAgent>();
        Player = GameObject.FindWithTag("Player");
    }

    // Update is called once per frame
    void Update()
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
        if (dis < 100 && canattack)
        {
            StartCoroutine(attacking());
        }
        if (dis < 5 && canattack)
        {
            StartCoroutine(Attack());
        }
        if (health <= 0)
        {
            SceneManager.LoadScene(0);
            gameObject.SetActive(false);
        }
    }
    public void ShotgunHit()
    {
        health -= 20;
        gameObject.GetComponent<VisualEffect>().Play();
    }
    public void DeagleHit()
    {
        health -= 50;
        gameObject.GetComponent<VisualEffect>().Play();
    }
    public void swordHit()
    {
        health -= 100;
        gameObject.GetComponent<VisualEffect>().Play();
    }
    IEnumerator attacking()
    {
        canattack = false;
        Instantiate(Bullet, Shootpoint.transform.position, Quaternion.identity);

        yield return new WaitForSeconds(2);
        canattack = true;
    }
    IEnumerator Attack()
    {
        canattack = false;
        gameObject.GetComponent<Animator>().Play("attack");
        yield return new WaitForSeconds(1f);
        canattack = true;

    }
}
