using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class GunAnimation : MonoBehaviour
{
    public Animation gun;
    public AudioSource gunSound;

    public Animation upAnim;
    public Animation downAnim;
    public Animation leftAnim;
    public Animation rightAnim;

    public Text score;

    public static int ammo = 10;


    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        score.text = "Ammo: " + ammo;
        if (ammo > 0)
        {
            if (Input.GetButtonDown("Fire1"))
            {
                ammo--;
                gunSound.Play();
                gun.Play();
                leftAnim.Play();
                rightAnim.Play();
                upAnim.Play();
                downAnim.Play();
            }
        }
        
    }
}
