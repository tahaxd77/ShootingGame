using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Shooting : MonoBehaviour
{
    public float damage = 5f;       // how much damage each shot does
    public float range = 100f;      // shooting range
    public Camera fpsCam;           // reference to the player camera

    void Update()
    {
        if (Input.GetButtonDown("Fire1")) // left click / Ctrl
        {
            Shoot();
        }
    }

    void Shoot()
    {
        RaycastHit hit;
        if (Physics.Raycast(fpsCam.transform.position, fpsCam.transform.forward, out hit, range))
        {
            // Check if the hit object has an Enemy component
            Enemy enemy = hit.collider.GetComponent<Enemy>();
            if (enemy != null)
            {
                enemy.DamageEnemy((int)damage);
            }
        }
    }
}

