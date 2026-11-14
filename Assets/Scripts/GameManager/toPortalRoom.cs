using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class toPortalRoom : MonoBehaviour
{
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
        if (other.gameObject.tag == "LeftController" || other.gameObject.tag == "RightController")
        {
            GameObject.FindWithTag("Manager").GetComponent<Manager>().bossCheckpoint1 = true;
            SceneManager.LoadScene("PortalRoom");
        }
    }
}
