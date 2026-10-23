using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;


public class Shotgun : MonoBehaviour
{
    [SerializeField] float Bullets;

    [SerializeField] InputActionReference fireActionLeft;
    [SerializeField] InputActionReference fireActionRight;


    [SerializeField] InputActionReference ReloadActionRight;

    [SerializeField] bool leftHand;

    [SerializeField] bool rightHand;

    [SerializeField] GameObject muzzle;

    [SerializeField] int ProjectileCount;


    [SerializeField] GameObject leftBarrel;
    [SerializeField] GameObject rightBarrel;
    // Start is called before the first frame update
    void Start()
    {
        Bullets = 2;
        ProjectileCount = 10;
    }

    // Update is called once per frame
    void Update()
    {
        if (fireActionRight.action.WasPressedThisFrame() && rightHand == true || fireActionLeft.action.WasPressedThisFrame() && leftHand == true)
        {
            for (int i = 0; i < ProjectileCount; i++)
            {
                Fire();
            }
            
        }
        if (ReloadActionRight.action.WasPressedThisFrame() && rightHand == true || ReloadActionRight.action.WasPressedThisFrame() && leftHand == true)
        {
            StartCoroutine(Reload());
        }
    }
    void Fire()
    {
        if (Bullets > 0)
        {
            if (Bullets == 2)
            {
                leftBarrel.GetComponent<MeshRenderer>().materials[0].SetFloat("_time", 1);
            }
            if (Bullets == 1)
            {
                rightBarrel.GetComponent<MeshRenderer>().materials[0].SetFloat("_time", 1);
            }
            Bullets--;
            RaycastHit hit;
            Vector3 dir = muzzle.transform.forward;
            Vector3 spread = Vector3.zero;

            spread += muzzle.transform.up * Random.Range(-1f, 1f);
            spread += muzzle.transform.right * Random.Range(-1f, 1f);
            dir += spread.normalized * Random.Range(0, 0.2f);
            if (Physics.Raycast(muzzle.transform.position, dir, out hit, 1000f))
            {
                //SpawnBulletTrail(hit.point - muzzle.transform.position);
                Debug.DrawLine(muzzle.transform.position, hit.point, Color.green, 10f);
                if (hit.transform.gameObject.tag == "Enemy")
                {

                    hit.transform.gameObject.GetComponent<WalkingEnemy>().DeagleHit();
                    Debug.Log("Hit");
                }
                if (hit.transform.gameObject.tag == "TutEnemy")
                {

                    hit.transform.gameObject.GetComponent<TutorialEnemy>().DeagleHit();
                    Debug.Log("Hit");
                }
                if (hit.transform.gameObject.tag == "Drone")
                {

                    hit.transform.gameObject.GetComponent<FlyingEnemy>().DeagleHit();
                    Debug.Log("Hit");
                }
            }
            
        }
    }
    IEnumerator Reload()
    {
        gameObject.GetComponent<Animator>().Play("Reload");
        yield return new WaitForSeconds(1f);
        rightBarrel.GetComponent<MeshRenderer>().materials[0].SetFloat("_time", 0);
        leftBarrel.GetComponent<MeshRenderer>().materials[0].SetFloat("_time", 0);
        Bullets = 2;
    }

    private void OnTriggerStay(Collider other)
    {
        if (other.tag == "LeftController")
        {
            
            leftHand = true;


        }
        if (other.tag == "RightController")
        {
            rightHand = true;
           

        }
    }
    private void OnTriggerExit(Collider other)
    {
        if (other.tag == "LeftController")
        {
            leftHand = false;
            


        }
        if (other.tag == "RightController")
        {
            rightHand = false;
            

        }
    }
}
