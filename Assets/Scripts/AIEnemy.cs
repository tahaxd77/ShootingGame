using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class AiEnemy : MonoBehaviour
{
    public NavMeshAgent enemy;
    public GameObject player;
    public RaycastHit moveRange;
    public float range = 10f;

    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        if (Physics.Raycast(gameObject.transform.position, gameObject.transform.position, out moveRange, range))
        {
            enemy.SetDestination(player.transform.position);

        }

    }
}
