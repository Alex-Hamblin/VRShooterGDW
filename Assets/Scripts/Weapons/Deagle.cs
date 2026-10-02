using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class Deagle : MonoBehaviour
{
    [SerializeField] InputActionReference fireActionLeft;
    [SerializeField] InputActionReference fireActionRight;

    [SerializeField] InputAction newFire;
    [SerializeField] InputActionProperty ReloadActionLeft;
    [SerializeField] InputActionProperty ReloadActionRight;

    [SerializeField] int bulletsLeft;

    [SerializeField] int MaxBullets;
    [SerializeField] GameObject muzzle;

    [SerializeField] GameObject bulletTrail;

    [SerializeField] GameObject lasersight;


    [SerializeField] bool leftHand;

    [SerializeField] bool rightHand;
    // Start is called before the first frame update
    void Start()
    {
        bulletsLeft = MaxBullets;
        lasersight.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {

        if (fireActionRight.action.WasPressedThisFrame() && rightHand == true || fireActionLeft.action.WasPressedThisFrame() && leftHand == true)
        {
            Fire();
        }
        if (ReloadActionRight.action.WasPressedThisFrame() && rightHand == true || ReloadActionLeft.action.WasPressedThisFrame() && leftHand == true)
        {
            Reload();
        }


    }
    void Fire()
    {
        if (bulletsLeft > 0)
        {
            
            bulletsLeft++;
            RaycastHit hit;
            if (Physics.Raycast(muzzle.transform.position, muzzle.transform.forward, out hit, 1000f))
            {
                //SpawnBulletTrail(hit.point - muzzle.transform.position);
                if (hit.transform.gameObject.tag == "Enemy")
                {
                    
                    hit.transform.gameObject.GetComponent<WalkingEnemy>().DeagleHit();
                    Debug.Log("Hit");
                }
                
            }
            else
            {
                //SpawnBulletTrail(muzzle.transform.forward * 1000);
            }


        }
    }
    void Reload()
    {
        bulletsLeft = MaxBullets;
    }
    void SpawnBulletTrail(Vector3 hitPos)
    {
        GameObject bulletTrailEffect = Instantiate(bulletTrail, muzzle.transform.position, Quaternion.identity);

        LineRenderer lineRenderer = bulletTrail.GetComponent<LineRenderer>();
        bulletTrailEffect.transform.position = muzzle.transform.position;
        lineRenderer.SetPosition(0, Vector3.zero);
        lineRenderer.SetPosition(1, hitPos);
        Destroy(bulletTrailEffect, 0.5f);
    }
    private void OnTriggerStay(Collider other)
    {
        if (other.tag == "LeftController")
        {
            lasersight.SetActive(true);
            leftHand = true;

        }
        if (other.tag =="RightController")
        {
            rightHand = true;
            lasersight.SetActive(true);
        }
    }
    private void OnTriggerExit(Collider other)
    {
        if (other.tag == "LeftController")
        {
            leftHand = false;
            lasersight.SetActive(false);

        }
        if (other.tag == "RightController")
        {
            rightHand = false;
            lasersight.SetActive(false);
        }
    }
}
