using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Inputs.Haptics;


public class Katana : MonoBehaviour
{
    [SerializeField] GameObject Left;
    [SerializeField] GameObject right;

    [SerializeField] bool leftCheck;

    [SerializeField] bool rightCheck;

    
    private void OnTriggerEnter(Collider other)
    {
        if (other.tag == "Enemy" || other.tag == "Drone" || other.name == "Bullet")
        {
            if (leftCheck == true)
            {
                Left.GetComponent<HapticImpulsePlayer>().SendHapticImpulse(0.3f,0.4f);
            }
            if (rightCheck == true)
            {
                right.GetComponent<HapticImpulsePlayer>().SendHapticImpulse(0.3f, 0.4f);
            }

        }
    }
    private void OnCollisionEnter(Collision other)
    {
        if (other.gameObject.tag == "Enemy" || other.gameObject.tag == "Drone" || other.gameObject.name == "Bullet")
        {
            if (leftCheck == true)
            {
                Left.GetComponent<HapticImpulsePlayer>().SendHapticImpulse(0.3f, 0.4f);
            }
            if (rightCheck == true)
            {
                right.GetComponent<HapticImpulsePlayer>().SendHapticImpulse(0.3f, 0.4f);
            }

        }
    }

    private void OnTriggerStay(Collider other)
    {
        if (other.gameObject.tag == "LeftController")
        {
            Left = other.gameObject;
            leftCheck = true;
        }
        if (other.gameObject.tag == "RightController")
        {
            right = other.gameObject;
            rightCheck = true;
        }
    }
    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject.tag == "LeftController")
        {
            Left = null;
            leftCheck = false;
        }
        if (other.gameObject.tag == "RightController")
        {
            right = null;
            rightCheck=false;
        }
    }
    
}
