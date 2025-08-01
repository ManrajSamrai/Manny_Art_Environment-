using UnityEngine;
using UnityEngine.AI;
using System.Collections;


public class RevampedGroundEnemy : MonoBehaviour
{ 

    private Transform target; // The target the enemy will follow
    private Player_Health healthScript; // Reference to the Player_Health script to check player health
    private NavMeshAgent navMeshAgent; // The NavMeshAgent component for pathfinding
    private float distance; // Distance to the target
    public float detectionDistance = 10.0f; // Distance within which the enemy will detect the player

    public float Ythreshold = 0.5f; // Threshold for vertical distance to consider the target on the same floor

    public Transform[] PatrolPoints;
    private int CurrentPatrolIndex = 0; // Index of the current patrol point
    public float returnspeedMultiplier = 1.0f; // Speed multiplier when returning to patrol point


    public bool chasingPlayer = false; // Flag to indicate if the enemy is currently chasing the player
    public bool overridePatrol = false; // Flag to indicate if the enemy should override patrol behavior
    public bool isCoolingDown = false; // Flag to indicate if the enemy is in cooldown state
    public float WarhornCooldown = 5.0f; // Cooldown time after the warhorn is used
    public float BumpDistance = 1.0f; // Distance at which the enemy will bump into the player
    public bool isBumped = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        navMeshAgent = GetComponent<NavMeshAgent>();
        target = GameObject.FindGameObjectWithTag("Player").transform; // Find the player GameObject and get its Transform
        healthScript = target.GetComponent<Player_Health>(); // Get the Player_Health component from the player GameObject
    }

    // Update is called once per frame
    void Update()
    {
        if (overridePatrol && !isCoolingDown)
        {
            StartCoroutine(Cooldown(WarhornCooldown)); // Start the cooldown coroutine when overrideToPatrol is true
            isCoolingDown = true; // Set the cooldown flag to true
        }


        FindDistance();

    }


    void MoveEnemy()
    {
        if (target != null)
        {
            navMeshAgent.SetDestination(target.position);
            navMeshAgent.stoppingDistance = 0.5f; // Set stopping distance to prevent the enemy from colliding with the player

            chasingPlayer = true; // Set chasingPlayer to true when the enemy is moving towards the player
        }
        
        if (target != null && overridePatrol == true)
        {
            chasingPlayer = false;
            Patrol();
        }
    }

    void FindDistance()
    {
        float floorDistance = Vector2.Distance(
            new Vector2(transform.position.x, transform.position.z),
            new Vector2(target.position.x, target.position.z));

        bool onSameFloor = Mathf.Abs(transform.position.y - target.position.y) < Ythreshold; // Adjust the threshold as needed

        if (floorDistance < detectionDistance && onSameFloor && HasLineOfSight())
        {
            MoveEnemy();
        }
        else
        {
            Patrol(); // If the player is not within detection range, patrol the assigned points
            Debug.Log("Player is out of detection range or not on the same floor.");
            return;
        }

        if (floorDistance < BumpDistance && onSameFloor && !isBumped)
        {
            
            StartCoroutine(Bump(2f)); // Start the bump coroutine when within bump distance
        }

    }

    void Patrol()
    {
        //-----------------------
        navMeshAgent.stoppingDistance = 0f;

        if (PatrolPoints.Length == 0) return; // Checks if there are any Patrol Points assigned to the enemy, if not it returns until there are.

        Transform patrolTarget = PatrolPoints[CurrentPatrolIndex]; // Gets the current patrol point based on the CurrentPatrolIndex

        float distancetotarget = Vector3.Distance(transform.position, patrolTarget.position);

        if (distancetotarget < 0.3f)
        {
            CurrentPatrolIndex = (CurrentPatrolIndex + 1) % PatrolPoints.Length;
            return;
        }


        // The Code Below is reused from the MoveTowards function, but instead of moving towards the player it moves towards the patrol point.
        // See above for more information on how this works.

        navMeshAgent.SetDestination(patrolTarget.position);

        //-----------------------
    }

    IEnumerator Cooldown(float cooldownTime)
    {
        isCoolingDown = true; // Set the cooldown flag to true
        yield return new WaitForSeconds(cooldownTime); // Wait for the specified cooldown time
        isCoolingDown = false; // Reset the cooldown flag after waiting
        overridePatrol = false; // Reset the override to patrol after the cooldown
    }

    IEnumerator Bump(float bumpTime)
    {
        isBumped = true; // Set the bump flag to true
        Debug.Log("Activated Once");

        healthScript.PlayerTakeDamage(); // Call the TakeDamage method from Player_Health script to damage the player

        navMeshAgent.speed = 1.0f; // Set the speed to a bump speed, adjust as needed
        yield return new WaitForSeconds(bumpTime); // Wait for the specified bump time
        isBumped = false; // Reset the bump flag after waiting
        navMeshAgent.speed = 2.0f; // Reset the speed back to normal, adjust as needed

    }



    bool HasLineOfSight()
    {
        Vector3 directionToTarget = (target.position - transform.position).normalized; // Calculate the direction to the target
        float distanceToPlayer = Vector3.Distance(transform.position, target.position); // Calculate the distance to the target

        if (Physics.Raycast(transform.position, directionToTarget, out RaycastHit hit, distanceToPlayer));
        {
            if (hit.collider.CompareTag("Player"))
            {
                return true; // If the raycast hits the player, return true
            }
            else
            {
                return false; // If the raycast hits something else, return false
            }
        }

        return false; // If no raycast hit, return false
    }


    void OnDrawGizmosSelected()
    {
        if (target != null)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawLine(transform.position, target.position);
        }
    }


}
