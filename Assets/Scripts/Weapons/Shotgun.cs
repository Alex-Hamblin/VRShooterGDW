using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.XR.Interaction.Toolkit.Inputs.Haptics;


public class Shotgun : MonoBehaviour
{
    [SerializeField] float Bullets;

    [SerializeField] InputActionReference fireActionLeft;
    [SerializeField] InputActionReference fireActionRight;

    [SerializeField] GameObject rumbleLeft;
    [SerializeField] GameObject rumbleRight;

    [SerializeField] InputActionReference ReloadActionRight;

    [SerializeField] bool leftHand;

    [SerializeField] bool rightHand;

    [SerializeField] GameObject muzzle;

    [SerializeField] int ProjectileCount;


    [SerializeField] GameObject leftBarrel;
    [SerializeField] GameObject rightBarrel;
    [SerializeField] float heat;

    [SerializeField] GameObject bulletTrail;

    [SerializeField] ParticleSystem  frontShot1;
    [SerializeField] ParticleSystem frontShot2;
    [SerializeField] ParticleSystem frontShot3;
    [SerializeField]ParticleSystem overheat1;
    [SerializeField] ParticleSystem overheat2;
    [SerializeField] ParticleSystem overheat3;

    // Start is called before the first frame update
    void Start()
    {
        
        heat = 0f;
        Bullets = 20;
        ProjectileCount = 10;
    }

    // Update is called once per frame
    void Update()
    {
        rightBarrel.GetComponent<MeshRenderer>().materials[0].SetFloat("_time", heat);
        leftBarrel.GetComponent<MeshRenderer>().materials[0].SetFloat("_time", heat);
        if (heat >= 1)
        {
            overheat1.Play();
            overheat2.Play();
            overheat3.Play();

        }
        
        if (fireActionRight.action.WasPressedThisFrame() && rightHand == true || fireActionLeft.action.WasPressedThisFrame() && leftHand == true)
        {
            if (heat <= 1 && Bullets > 0)
            {
                if (leftHand)
                {
                    gameObject.GetComponent<AudioSource>().Play();
                    rumbleLeft.gameObject.GetComponent<HapticImpulsePlayer>().SendHapticImpulse(0.6f, 0.2f);
                }
                if (rightHand)
                {
                    gameObject.GetComponent<AudioSource>().Play();
                    rumbleRight.gameObject.GetComponent<HapticImpulsePlayer>().SendHapticImpulse(0.6f, 0.2f);
                }
            }
            for (int i = 0; i < ProjectileCount; i++)
            {
                Fire();
            }
            heat += 0.5f;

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
            
            Bullets--;
            RaycastHit hit;
            Vector3 dir = muzzle.transform.forward;
            Vector3 spread = Vector3.zero;
            frontShot1.Play();
            frontShot2.Play();
            frontShot3.Play();

              
            spread += muzzle.transform.up * Random.Range(-1f, 1f);
            spread += muzzle.transform.right * Random.Range(-1f, 1f);
            dir += spread.normalized * Random.Range(0, 0.2f);
            //SpawnBulletTrail(dir * 1000);
            if (Physics.Raycast(muzzle.transform.position, dir, out hit, 1000f))
            {
                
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
                if (hit.transform.gameObject.tag == "Boss")
                {
                    hit.transform.gameObject.GetComponent<BossEnemy>().ShotgunHit();
                }
                if (hit.transform.gameObject.tag == "Button")
                {
                    hit.transform.gameObject.GetComponent<GateButton>().DeagleHit();
                }
            }
            
        }
    }
    IEnumerator Reload()
    {
        
        gameObject.GetComponent<Animator>().Play("Reload");
        yield return new WaitForSeconds(1f);
        overheat1.Stop();
        overheat2.Stop();
        overheat3.Stop();
        heat = 0f;
        Bullets = 20;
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

    private void OnTriggerStay(Collider other)
    {
        if (other.tag == "LeftController")
        {
            
            leftHand = true;
            rumbleLeft = other.gameObject;

        }
        if (other.tag == "RightController")
        {
            rightHand = true;
           rumbleRight = other.gameObject;

        }
    }
    private void OnTriggerExit(Collider other)
    {
        if (other.tag == "LeftController")
        {
            leftHand = false;

            rumbleLeft = null;

        }
        if (other.tag == "RightController")
        {
            rightHand = false;
            
            rumbleRight = null;
        }
    }
}
