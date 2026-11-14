using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PortalManager : MonoBehaviour
{
    [SerializeField] GameObject BossPortal;

    [SerializeField] Manager manager;
    // Start is called before the first frame update
    void Start()
    {

        BossPortal.SetActive(false);
        manager = GameObject.FindWithTag("Manager").GetComponent<Manager>();
    }

    // Update is called once per frame
    void Update()
    {
        if (manager.bossCheckpoint1 == true)
        {
            BossPortal.SetActive(true);
        }
    }
}
