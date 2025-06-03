using UnityEngine;

public class HomeRadius : MonoBehaviour
{

    public float radius = 5f; // The radius of the home area

    private RollingEnemy EnemyScript;

    bool PlayerInRadius = false; // Boolean to check if the player is within the home radius




    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        Collider[] hits = Physics.OverlapSphere(transform.position, radius); // Overlap sphere from the position of the enemy with the detection radius. 
        foreach (Collider hit in hits)
        {
            if (hit.CompareTag("Player"))
            {
                // If the player is within the home radius, you can add your logic here
                Debug.Log("Player is within the home radius.");

                PlayerInRadius = true; // Set the boolean to true if the player is within the radius

            }
            else
            {
                // If the player is not within the home radius, you can add your logic here
                //Debug.Log("Player is outside the home radius.");
            }

            if (PlayerInRadius)
            {
                foreach (Collider enemyHit in hits)
                {
                    if (hit.CompareTag("Enemy")) // If the hit object is an enemy, you can add your logic here
                    {
                        EnemyScript = hit.GetComponent<RollingEnemy>();

                        if (EnemyScript != null)
                        {
                            EnemyScript.chasingPlayer = true; // Set the enemy's chasingPlayer variable to true
                            Debug.Log("Enemy is now chasing the player.");
                        }
                        else
                        {
                            Debug.LogWarning("EnemyScript component not found on the hit object.");
                        }

                    }
                }
            }

            
        }
    }




    


}
