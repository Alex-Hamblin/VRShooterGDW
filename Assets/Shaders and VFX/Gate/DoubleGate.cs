using System;
using UnityEngine;

public class DoubleGate : MonoBehaviour
{
    

    [SerializeField] GateButton gate1;
    [SerializeField] GateButton gate2;

    [SerializeField] GameObject door;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (gate1.health <= 0 && gate2.health <= 0)
        {
            door.SetActive(false);
            gameObject.GetComponent<DoubleGate>().enabled = false;
        }
    }
    
}
