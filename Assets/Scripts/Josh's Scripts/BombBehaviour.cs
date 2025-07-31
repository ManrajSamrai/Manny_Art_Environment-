using UnityEngine;
using System.Collections.Generic; // Importing for List<T> usage, if needed
using System.Collections; // Importing for IEnumerator usage, if needed
using FMODUnity;
public class BombBehaviour : MonoBehaviour
{

    [Range(0f, 5f)]public float explosionTimer = 0.1f; // Time before the bomb explodes
    [Range(0f, 5f)] public float explosionRadius = 1f; 

    public GameObject explosionEffect; // Assign an explosion effect in the inspector

    private Player_Health playerHealth;
    private bool _exploded = false;

    StudioEventEmitter _explodeSound;

    private void Awake()
    {
        _explodeSound = GetComponent<StudioEventEmitter>();
    }
    private void OnCollisionEnter(Collision collision)
    {
        if (_exploded) return;
        Explode();
        PlayExplodeSound();
    }

    void Explode()
    {
        _exploded = true;
        StartCoroutine(WaitAndDestroy(explosionTimer)); // Start the coroutine to wait and destroy the bomb after 2 seconds

    }


    IEnumerator WaitAndDestroy(float waitTime)
    {
        yield return new WaitForSeconds(waitTime);

        Quaternion rotation = Quaternion.Euler(-90f, 0f, 0f);

        // Spawn a detached explosion effect at the current position
        //ParticleSystem explosion = Instantiate(explosionEffect, transform.position, rotation);
        //explosion.Play();

        //// Optional: destroy the particle system after its duration
        //Destroy(explosion.gameObject, explosion.main.duration + explosion.main.startLifetime.constantMax);
        Instantiate(explosionEffect, transform.position, Quaternion.identity);

        Collider[] hits = Physics.OverlapSphere(transform.position, explosionRadius);

        foreach (Collider hit in hits)
        {
            if (hit.CompareTag("Player"))
            {
                Debug.Log("Player hit by explosion!");

                playerHealth = hit.GetComponent<Player_Health>();

                playerHealth.PlayerTakeDamage();


                // Example: damage the player
                // hit.GetComponent<PlayerHealth>()?.TakeDamage(50);

                break; // Only need to detect once
            }
        }

        Destroy(gameObject); // Destroy the bomb after a delay
    }



    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, explosionRadius);
    }

    void PlayExplodeSound() 
    {
        if (_explodeSound == null) {return;}
        _explodeSound.Play();

    }

}
