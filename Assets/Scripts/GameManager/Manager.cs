using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class Manager : MonoBehaviour
{
    [SerializeField] InputActionReference Reset;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Reset.action.WasPressedThisFrame())
        {
           Array arr = GameObject.FindGameObjectsWithTag("Enemy");
            foreach (var item in arr)
            {
                gameObject.SetActive(true);
            }
        }
    }
}
