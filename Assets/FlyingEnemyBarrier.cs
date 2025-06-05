using UnityEngine;


public class FlyingEnemyBarrier : MonoBehaviour
{

    public float detectionRadius = 10f; // The radius in which the enemy will detect the player
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        Collider[] hits = Physics.OverlapSphere(transform.position, detectionRadius);
        foreach (Collider hit in hits)
        {
            if(hit.CompareTag("FlyingEnemy)"))
            {

            }
        }
    }
}
