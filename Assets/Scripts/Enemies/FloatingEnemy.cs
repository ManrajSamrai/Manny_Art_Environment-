// -----------------------------------------------------------------------------
// File: Levitation
// Author: Joshua Byrne
// Contributors: Joshua Byrne, Scott Tinsley
//
// - Josh Byrne
//
// Created: 02/06/2025
//
// Description: This is a floating enemy that when in line of sight will target and go towards the player.
// 
// Unity Version: [6000.0.50f1 Hopefully this is the version you're on]
// Project: [Lost Realms]
// 
// Date last modified: [The date the last changes were made to this script, again in DD/MM/YY format]
//
//  02/06/2025
//  16/06/2025
//  24/06/2025
//  15/07/2025
//  21/07/2025
//
// Last modified by: [If you're the last person to modify this script, put your name here and update the date above.]
//
// - George Barrett

using System.Collections;
using UnityEngine;

public class Levitation : MonoBehaviour
{
    private SphereCollider sc; // This is used to find the player beforehand for ease of reuse for the designers

    [Header("Enemy Stats")]
    public float moveSpeed = 5f; // This is the enemy's movement speed
    public float rotationSpeed = 5f; // This is how fast the enemy rotates towards the player when its in range
    public float detectionRadius = 10f; // This is the radius in which the enemy will start following the player when entered
    [Range(0f, 50f)] public float stoppingDistance = 1f; // This is the distance at which the enemy will stop moving towards the player, it will still face the player though
    [Range(0f, 1f)] public float BumpMultiplier = 2f; // This is the multiplier for the speed when the enemy is bumped by the player, it will return to its original speed after 2 seconds



    public float BumpTimer = 2f;


    [Header("Patrol Stats")]
    public Transform[] PatrolPoints;
    private int CurrentPatrolIndex = 0;
    public float returnSpeedMultiplier = 1.2f;


    [Header("Private Variables")]
    private Transform player; // The Players Transform
    private Rigidbody rb; // This is the Enemy's rigidbody
    public bool chasingPlayer = false;
    public bool isBumped = false; // This is used to check if the enemy has been bumped by the player, and if so it will return to its patrol point at a faster speed
    private float originalSpeed; // This is used to store the original speed of the enemy before it gets bumped
    public bool overrideToPatrol = false;
    private bool isCoolingDown = false;
    public float WarhornCooldown = 2f; // This is the cooldown for the warhorn ability, which overrides the patrol to chase the player


    [Header("Floating Settings")]
    public float minHeight = 5f;
    public float groundCheckDistance = 5f;
    public bool isYFrozen = false; // Whether the enemy's Y position is frozen or not

    [Header("PlayerDamage")]
    [SerializeField] float laserlength = 1.5f;
    [SerializeField] float lasercooldown = 5f;
    private float lastlaserhittime = -999f;

    void Start()
    {




        SphereCollider[] sphereColliders = GetComponents<SphereCollider>();
        foreach (SphereCollider col in sphereColliders)
        {
            if (col.isTrigger)
            {
                sc = col; // Finds the first SphereCollider that is a trigger and assigns it to the sc variable
                break;
            }
        }

        //-----------------------

        // Gets the players RigidBody, and the freezes its X and Z rotation in order to keep the enemy upright.

        rb = GetComponent<Rigidbody>();
        rb.useGravity = false;
        rb.constraints = RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ;


        //-----------------------

        // This is used to find the player beforehand for ease of reuse for the designers
        // It finds the gameobject with the tag of Player, and if its not found it outputs
        // it to the debug log


        GameObject PlayerObj = GameObject.FindGameObjectWithTag("Player");
        if (PlayerObj != null)
        {
            player = PlayerObj.transform;
        }
        else
        {
            Debug.Log("Player Not Found :( ");
        }

        //-----------------------


        // The below is just checking if there's any patrol points assigned to the Enemy

        if (PatrolPoints.Length == 0)
        {
            Debug.LogWarning("No Patrol Points Assigned :(");
        }


        //-----------------------
    }

    void FixedUpdate()
    {

        if (overrideToPatrol)
        {
            StartCoroutine(Cooldown(WarhornCooldown)); // Start the cooldown coroutine when overrideToPatrol is true
            isCoolingDown = true; // Set the cooldown flag to true
        }

        if (player == null) return; // If theres no player, dont run any code.

        Collider[] hits = Physics.OverlapSphere(transform.position, detectionRadius); // Overlap sphere from the position of the enemy with the detection radius.
        chasingPlayer = false; // Nothing has been done yet so the enemy isnt constantly chasing the player.

        //-----------------------

        // The chunk below checks all of the objects within the determined radius, and if any of them have the tag "Player" it will set chasingPlayer to true


        foreach (Collider hit in hits)
        {
            if (hit.CompareTag("Player"))
            {
                Vector3 enemyEyePosition = transform.position + Vector3.up * 0.1f;

                if (!Physics.Linecast(enemyEyePosition, player.position, out RaycastHit hitInfo))
                {
                    chasingPlayer = true;
                    break;
                }

                else if (hitInfo.collider.CompareTag("Player"))
                {
                    chasingPlayer = true;
                    break;
                }
            }
        }

        //-----------------------

        // We then check if chasingPlayer is true, and if it is we face the player and move towards them.
        // If not, we will patrol the assigned patrol points.

        if (overrideToPatrol) // If overrideToPatrol is true, we will patrol regardless of the player being in range.
        {
            chasingPlayer = false; // Set chasingPlayer to false so it doesn't chase the player.
            Patrol(); // Call the Patrol function.
        }

        if (chasingPlayer)
        {

            MoveTowards(player.position);
            AttackPlayer();
        }
        else
        {
            Patrol();
        }

        //-----------------------
    }

    // This is used to Move the enemy towards the player
    // // It calculates the direction from the enemy to the player, normalizes it, and then multiplies it by the move speed.

    public void MoveTowards(Vector3 target)
    {
        Vector3 direction = (target - transform.position);
        float distance = direction.magnitude;

        if (distance <= stoppingDistance && chasingPlayer)
        {
            // Stop moving if we're close enough to the player
            rb.linearVelocity = Vector3.zero;
            FaceDirection(direction.normalized);
            return;
        }

        direction.Normalize();

        // Floating logic
        if (Physics.Raycast(transform.position, Vector3.down, out RaycastHit hit, groundCheckDistance))
        {
            float distanceToGround = hit.distance;
            if (distanceToGround < minHeight && direction.y < 0)
            {
                direction.y = 0.5f;
            }
        }

        // Movement
        rb.linearVelocity = direction * moveSpeed;

        FaceDirection(direction);
    }


    public void Patrol()
    {
        //-----------------------

        if (PatrolPoints.Length == 0) return; // Checks if there are any Patrol Points assigned to the enemy, if not it returns until there are.

        Transform patrolTarget = PatrolPoints[CurrentPatrolIndex]; // Gets the current patrol point based on the CurrentPatrolIndex

        if (Vector3.Distance(transform.position, patrolTarget.position) < 0.5) // Checks if the enemy is close enough to the patrol point to switch to the next one
            CurrentPatrolIndex = (CurrentPatrolIndex + 1) % PatrolPoints.Length; // If so, it increments the CurrentPatrolIndex and wraps it around if it exceeds the length of the PatrolPoints array

        //-----------------------

        MoveTowards(patrolTarget.position);



        //-----------------------

    }

    private void OnTriggerEnter(Collider other)
    {
        //-----------------------

        if (other.CompareTag("Player") && !isBumped)
        {
            isBumped = true; // If the enemy collides with the player, it sets isBumped to true
            StartCoroutine(BumpCoroutine());
        }

        //-----------------------
    }

    IEnumerator BumpCoroutine()
    {
        //-----------------------

        Debug.Log("OUW");

        originalSpeed = moveSpeed; // Stores the original speed of the enemy

        sc.enabled = false; // Disables the SphereCollider to prevent further collisions while bumped

        moveSpeed = moveSpeed * BumpMultiplier;

        yield return new WaitForSeconds(BumpTimer); // Waits for 2 seconds before returning to the original speed

        moveSpeed = originalSpeed; // Resets the speed back to the original speed

        sc.enabled = true; // Re-enables the SphereCollider after the bump effect is over

        isBumped = false; // Resets isBumped to false

        //-----------------------
    }

    public void Knockback(Vector3 sourcePosition, float force = 5f)
    {
        Vector3 direction = (transform.position - sourcePosition).normalized;
        direction.y = 0f; // Ensures the knockback is horizontal

        rb.AddForce(direction * force, ForceMode.Impulse); // Applies an impulse force in the direction away from the source position
    }

    public void FaceDirection(Vector3 direction)
    {
        //-----------------------



        if (direction != Vector3.zero) // Checks if the direction is not zero to avoid errors when looking at the player
        {
            Quaternion TargetRotation = Quaternion.LookRotation(direction, Vector3.up); // Creates a target rotation based on the direction to the player
            rb.rotation = Quaternion.Slerp(rb.rotation, TargetRotation, Time.fixedDeltaTime * rotationSpeed); // Smoothly rotates the enemy towards the player using Slerp
        }

        //-----------------------
    }

    IEnumerator Cooldown(float cooldownTime)
    {
        isCoolingDown = true; // Set the cooldown flag to true
        yield return new WaitForSeconds(cooldownTime); // Wait for the specified cooldown time
        isCoolingDown = false; // Reset the cooldown flag after waiting
        overrideToPatrol = false; // Reset the override to patrol after the cooldown
    }

    // This is used to draw the detection radius in the editor, and the patrol points if they are assigned.

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, detectionRadius);

        if (PatrolPoints != null)
        {
            Gizmos.color = Color.green;
            foreach (Transform point in PatrolPoints)
            {
                if (point != null)
                    Gizmos.DrawWireSphere(point.position, 0.3f);
            }
        }

        // Show raycast for debugging hover check
        Gizmos.color = Color.yellow;
        Gizmos.DrawLine(transform.position, transform.position + Vector3.down * groundCheckDistance);
    }

    void AttackPlayer()
    {
        if (Time.time - lastlaserhittime < lasercooldown) return;

        Vector3 origin = transform.position + Vector3.up * 0.1f;
        Vector3 direction = (player.position - origin).normalized;

        if (Physics.Raycast(origin, direction, out RaycastHit hit, laserlength))
        {
            if (hit.collider.CompareTag("Player"))
            {
                Debug.Log("Player hit by laser!");
                //DAMAGEPLAYERHERE
                hit.collider.gameObject.GetComponent<Player_Health>().PlayerTakeDamage();

                lastlaserhittime = Time.time;
            }
        }
    }
}