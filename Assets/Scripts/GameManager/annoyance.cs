using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class annoyance : MonoBehaviour
{
    [SerializeField] Material Glitch;
    [SerializeField] float power;
    [SerializeField] bool check;
    [SerializeField] float alpha;
    // Start is called before the first frame update
    void Start()
    {
        power = 1f;
        alpha = 0;
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        Glitch.SetFloat("_power", power);
        Glitch.SetFloat("_alpha", alpha);
        if (check && power <= 0)
        {
            alpha = 1f;
            power -= 0.04f;
        }
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "LeftController" || other.gameObject.tag == "RightController")
        {

            StartCoroutine(CyberTransition());
        }
    }
    private IEnumerator CyberTransition()
    {
        alpha = 1f;
        check = true;
        yield return new WaitForSeconds(1);
        SceneManager.LoadScene("Cyberpunk");
    }
}
