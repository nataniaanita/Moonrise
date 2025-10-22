using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Weapon : MonoBehaviour
{
    public int damageAmount = 20;
    void Start()
    {
    }

    private void OnTriggerEnter(Collider other)
    {
        // Destroy(transform.GetComponent<RigidBody>());
        if (other.tag == "Enemy")
        {
            // ini biar arrowny ngikutin enemynya:
            // transform.parent = other.transform;
            other.GetComponent<Enemy>().TakeDamage(damageAmount);
        }
    }
}
