using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;


public class Manager : MonoBehaviour
{
    
    [SerializeField] public bool bossCheckpoint1;
    [SerializeField] public bool bossCheckpoint2;
    // Start is called before the first frame update


    void Start()
    {
        DontDestroyOnLoad(gameObject);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
