using UnityEngine;

public class HomeRadius : MonoBehaviour
{

    public float radius = 5f; // The radius of the home area

    private RollingEnemy EnemyScript;

    private Transform player; // Reference to the player's transform

    bool PlayerInRadius = false; // Boolean to check if the player is within the home radius

    private Rigidbody rb; // Reference to the enemy's rigidbody




    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        player = null; // Reset the player each frame
        PlayerInRadius = false; // Reset flag

        Collider[] hits = Physics.OverlapSphere(transform.position, radius);

        // First, find the player
        foreach (Collider hit in hits)
        {
            if (hit.CompareTag("Player"))
            {
                player = hit.transform;
                PlayerInRadius = true;
                Debug.Log("Player is within the home radius.");
                break; // We only need to find one player
            }
        }

        if (!PlayerInRadius || player == null)
        {
            Debug.Log("Player not found in radius.");
            return;
        }

        // Then, loop through and find enemies and make them chase
        foreach (Collider enemyhit in hits)
        {
            if (enemyhit.CompareTag("Enemy"))
            {
                EnemyScript = enemyhit.GetComponent<RollingEnemy>();
                rb = enemyhit.GetComponent<Rigidbody>();

                if (EnemyScript != null && rb != null)
                {
                    FindandChasePlayer();
                    EnemyScript.chasingPlayer = true;
                    Debug.Log("Enemy is now chasing the player.");
                }





                void FindandChasePlayer()
                {
                    //-----------------------

                    Vector3 direction = transform.position - player.position; // gets the direction from the enemy to the player
                    direction.y = 0; // Sets the Y component to 0 to keep the enemy upright

                    //-----------------------

                    if (direction != Vector3.zero) // Checks if the direction is not zero to avoid errors when looking at the player
                    {
                        Quaternion TargetRotation = Quaternion.LookRotation(direction); // Creates a target rotation based on the direction to the player
                        transform.rotation = Quaternion.Slerp(transform.rotation, TargetRotation, Time.deltaTime * EnemyScript.rotationSpeed); // Smoothly rotates the enemy towards the player using Slerp
                    }

                    //-----------------------

                    //Gets direction of the player from the enemy's position

                    Vector3 velocity = direction * EnemyScript.moveSpeed; // Calculates the velocity based on the direction and move speed



                    rb.linearVelocity = velocity; // Apply the correct velocity   


                }

                void OnDrawGizmosSelected()
                {
                    Gizmos.color = Color.red;
                    Gizmos.DrawWireSphere(transform.position, radius);

                }

            }
        }
    }
}
