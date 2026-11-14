using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Teleport : MonoBehaviour
{
    [SerializeField] GameObject teleport;
    [SerializeField] GameObject player;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.tag == "Player "|| other.tag== "LeftController" || other.tag == "RightController")
        {
            player.transform.position = teleport.transform.position;
            //SceneManager.LoadScene(0);
        }
    }
}
