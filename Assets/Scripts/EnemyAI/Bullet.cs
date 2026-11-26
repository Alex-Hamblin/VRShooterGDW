using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Bullet : MonoBehaviour
{
    [SerializeField] Rigidbody rb;
    [SerializeField] GameObject player;
    [SerializeField] float speed;
    // Start is called before the first frame update
    void Start()
    {
        gameObject.transform.parent = null;
        player = GameObject.FindWithTag("Player");
        rb = GetComponent<Rigidbody>();
        rb.linearVelocity = (player.transform.position -gameObject.transform.position) * speed;
    }

   
    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "Player")
        {
            other.gameObject.GetComponent<Player>().Health -= 20;
            other.gameObject.GetComponent<Player>().alphaValue = 1;
            Destroy(gameObject);
        }
        else
        {
            //Destroy(gameObject);
        }
        if (other.gameObject.tag == "Sword" && gameObject.tag != "PlayerBullet")
        {
            gameObject.tag = "PlayerBullet";
            rb.linearVelocity = rb.linearVelocity * -1;
            
        }
        if (other.tag == "Environment")
        {
            Destroy(gameObject);
        }


    }
    private void OnTriggerStay(Collider other)
    {
        
        
    }

}
