using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class Player : MonoBehaviour
{
    [SerializeField] public float Health;

    [SerializeField] Slider healthbar;

    [SerializeField] Material ScreenEffect;
    [SerializeField] public float alphaValue;
    // Start is called before the first frame update
    void Start()
    {
        Health = 100;
    }

    // Update is called once per frame
   
    private void FixedUpdate()
    {
        ScreenEffect.SetFloat("_Alpha", alphaValue);
        healthbar.value = Health;
        if (alphaValue > 0)
        {
            alphaValue -= 0.05f;
        }
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "Melee")
        {
            Health -= 20;
            alphaValue = 1;
        }
        if (Health <= 0)
        {
            SceneManager.LoadScene("PortalRoom");
        }
        
    }
    

}
