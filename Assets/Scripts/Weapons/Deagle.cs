using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using UnityEngine.XR.Interaction.Toolkit.Inputs.Haptics;

public class Deagle : MonoBehaviour
{
    [SerializeField] InputActionReference fireActionLeft;
    [SerializeField] InputActionReference fireActionRight;

    [SerializeField] GameObject RumbleLeft;
    [SerializeField] GameObject RumbleRight;
    [SerializeField] Material restOfGun;

    //[SerializeField] InputActionReference ReloadActionLeft;
    [SerializeField] InputActionReference ReloadActionRight;

    [SerializeField] InputAction aaa;
    [SerializeField] GameObject muzzle;

    [SerializeField] GameObject bulletTrail;

    [SerializeField] GameObject lasersight;

    [SerializeField] GameObject topBarrel;

    [SerializeField] GameObject bottomBarrel;

    [SerializeField] float Heat;
    [SerializeField] bool leftHand;

    [SerializeField] bool rightHand;

    [SerializeField] GameObject Cylinder;
    [SerializeField] GameObject barrel;

    [SerializeField] bool canFire;

    [SerializeField] Animator animator;

    [SerializeField] float heatIncreaseRate;
    // Start is called before the first frame update



    [SerializeField] Slider slider;
    [SerializeField] GameObject BulletTrail;


    [SerializeField] GameObject Particles;

    [SerializeField] ParticleSystem shoteffect;
    bool reloading;
    void Start()
    {
        Particles.SetActive(false);
        lasersight.SetActive(false);
        canFire = true;
        Heat = 0;
        heatIncreaseRate = 0.125f;
        
        //lineRenderer.enabled = false;
    }

    // Update is called once per frame
    void Update()
    {
        
        if (reloading)
        {
            canFire = false;
        }
        slider.value = Heat;
        if (fireActionRight.action.WasPressedThisFrame() && rightHand == true || fireActionLeft.action.WasPressedThisFrame() && leftHand == true)
        {
            Fire();
            
        }
        if (ReloadActionRight.action.WasPressedThisFrame() && rightHand == true || ReloadActionRight.action.WasPressedThisFrame() && leftHand == true)
        {
            StartCoroutine(Reload());
        }
        topBarrel.GetComponent<MeshRenderer>().materials[1].SetFloat("_time",Heat);
        bottomBarrel.GetComponent<MeshRenderer>().materials[1].SetFloat("_time", Heat);
        
    }
    private void FixedUpdate()
    {
        if (Heat > 0.0006f)
        {
            Heat -= 0.0006f;
        }
        
        if (Heat >= 1)
        {
            StartCoroutine(Reload());
            Heat -= 0.01f;
            
            
        }
        if (Heat + heatIncreaseRate >1 && !reloading)
        {
            Particles.SetActive(true);
        }
        else if (heatIncreaseRate + Heat < 1 && !reloading)
        {
            Particles.SetActive(false);
        }
    }
    void Fire()
    {
        if (Heat + heatIncreaseRate < 1f && canFire)
        {
            if (leftHand)
            {
                RumbleLeft.GetComponent<HapticImpulsePlayer>().SendHapticImpulse(0.3f, 0.2f);
            }
            if (rightHand)
            {
                RumbleRight.GetComponent<HapticImpulsePlayer>().SendHapticImpulse(0.3f, 0.2f);
            }
            StartCoroutine(FireAnim());
           gameObject.GetComponent<AudioSource>().Play();
            Heat += heatIncreaseRate;
            shoteffect.Play();
            RaycastHit hit;
            if (Physics.Raycast(muzzle.transform.position, muzzle.transform.forward, out hit, 1000f))
            {
                SpawnBulletTrail(hit.point - muzzle.transform.position);
                //SpawnBulletTrail(hit.point - muzzle.transform.position);
                if (hit.transform.gameObject.tag == "Enemy")
                {
                    
                    
                    hit.transform.gameObject.GetComponent<WalkingEnemy>().hit.transform.position = hit.point;
                    Vector3 dir = hit.transform.position - transform.position;
                    Vector3 look = -dir;
                    hit.transform.gameObject.GetComponent<WalkingEnemy>().hit.transform.rotation = Quaternion.LookRotation(-look);
                    hit.transform.gameObject.GetComponent<WalkingEnemy>().DeagleHit();
                    Debug.Log("Hit");
                }
                if (hit.transform.gameObject.tag == "TutEnemy")
                {
                    hit.transform.gameObject.GetComponent<TutorialEnemy>().hit.transform.position = hit.point;
                    Vector3 dir = hit.transform.position - transform.position;
                    Vector3 look = -dir;
                    hit.transform.gameObject.GetComponent<TutorialEnemy>().hit.transform.rotation = Quaternion.LookRotation(-look);
                    
                    hit.transform.gameObject.GetComponent<TutorialEnemy>().DeagleHit();
                    
                    Debug.Log("Hit");
                }
                if (hit.transform.gameObject.tag == "Drone")
                {
                    hit.transform.gameObject.GetComponent<FlyingEnemy>().hit.transform.position = hit.point;
                    Vector3 dir = hit.transform.position - transform.position;
                    Vector3 look = -dir;
                    hit.transform.gameObject.GetComponent<FlyingEnemy>().hit.transform.rotation = Quaternion.LookRotation(-look);
                    hit.transform.gameObject.GetComponent<FlyingEnemy>().DeagleHit();

                    Debug.Log("Hit");
                }
                if (hit.transform.gameObject.tag == "Boss")
                {
                    hit.transform.gameObject.GetComponent<BossEnemy>().DeagleHit();
                }
                if (hit.transform.gameObject.tag == "Button")
                {
                    hit.transform.gameObject.GetComponent<GateButton>().DeagleHit();
                }




            }
            
            else
            {
                SpawnBulletTrail(muzzle.transform.forward.normalized );
            }


        }
    }
    private IEnumerator Reload()
    {
        Particles.SetActive(true);
        canFire = false;
        reloading = true;
        lasersight.SetActive(false);
        Heat =Mathf.Lerp(Heat, 0,1f);
        animator.Play("Reload");
        Cylinder.GetComponent<MeshRenderer>().materials[0].SetFloat("_alpha", 1f);
        //restOfGun.SetFloat("_alpha", 0.1f);
        barrel.GetComponent<MeshRenderer>().materials[0].SetFloat("_alpha", 0.1f);
        barrel.GetComponent<MeshRenderer>().materials[1].SetFloat("_alpha", 1f);
       
        yield return new WaitForSeconds(3.1f);
          Particles.SetActive(false);
        Cylinder.GetComponent<MeshRenderer>().materials[0].SetFloat("_alpha", 0);
        //restOfGun.SetFloat("_alpha", 0.0f);
        barrel.GetComponent<MeshRenderer>().materials[0].SetFloat("_alpha", 0);
        barrel.GetComponent<MeshRenderer>().materials[1].SetFloat("_alpha", 0f);
        lasersight.SetActive(true);
        reloading = false;
        canFire = true;
    }
   
    private void OnTriggerStay(Collider other)
    {
        if (other.tag == "LeftController")
        {
            lasersight.SetActive(true);
            RumbleLeft = other.gameObject;
            leftHand = true;

         
        }
        if (other.tag =="RightController")
        {
            rightHand = true;
            lasersight.SetActive(true);
            RumbleRight = other.gameObject;
            
        }
    }
    private void OnTriggerExit(Collider other)
    {
        if (other.tag == "LeftController")
        {
            leftHand = false;
            lasersight.SetActive(false);
            RumbleLeft = null;

        }
        if (other.tag == "RightController")
        {
            rightHand = false;
            lasersight.SetActive(false);
            RumbleRight= null;
            
        }
    }
    private IEnumerator FireAnim()
    {
        canFire = false;
        animator.Play("Fire");
        //Cylinder.GetComponent<MeshRenderer>().materials[0].SetFloat("_alpha", 0.1f);
        barrel.GetComponent<MeshRenderer>().materials[0].SetFloat("_alpha", 0.1f);
        barrel.GetComponent<MeshRenderer>().materials[1].SetFloat("_alpha", 1f);
        yield return new WaitForSeconds(0.2f);
        barrel.GetComponent<MeshRenderer>().materials[0].SetFloat("_alpha", 0);
        barrel.GetComponent<MeshRenderer>().materials[1].SetFloat("_alpha", 0f);
        //Cylinder.GetComponent<MeshRenderer>().materials[0].SetFloat("_alpha", 0);
        yield return new WaitForSeconds(0.3f);
        
        canFire = true;
    }
    void SpawnBulletTrail(Vector3 hitPos)
    {
        GameObject bulletTrailEffect = Instantiate(bulletTrail, muzzle.transform.position, Quaternion.identity);

        LineRenderer lineRenderer = bulletTrailEffect.GetComponent<LineRenderer>();
        bulletTrailEffect.transform.position = muzzle.transform.position;
        lineRenderer.SetPosition(0, Vector3.zero);
        lineRenderer.SetPosition(1, hitPos);
        Destroy(bulletTrailEffect, 0.5f);
    }

}
