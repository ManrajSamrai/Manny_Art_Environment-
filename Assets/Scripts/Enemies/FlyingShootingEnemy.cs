// -----------------------------------------------------------------------------
// File: FlyingShootingEnemy
// Author: Joshua Byrne
// Contributors: Joshua Byrne, Scott Tinsley
//
// - Josh Byrne
//
// Created: 02/06/2025
//
// Description: This is meant to detect the player, find its position, then move the enemy towards the player.
//              In addition, it will patrol between assigned points if the player is not in range.
//              If the Player leaves the radius after the enemy has started chasing it, the enemy will return to its patrol points.
//              It also shoots the player and will not target them if it dose not have a clear line of sight.
// 
// Unity Version: [6000.0.50f1 Hopefully this is the version you're on]
// Project: [Lost Realms]
// 
// Date last modified: [The date the last changes were made to this script, again in DD/MM/YY format]
//
//  02/06/2025
//  16/06/2025
//  24/06/2025
//
// Last modified by: [If you're the last person to modify this script, put your name here and update the date above.]
//
// - Scott

using UnityEngine;
using UnityEngine.Rendering;
using System.Collections;

public class FlyingShootingEnemy : MonoBehaviour
{
    [Header("Enemy Stats")]
    public float moveSpeed = 5f; // This is the enemy's movement speed
    public float rotationSpeed = 5f; // This is how fast the enemy rotates towards the player when its in range
    public float detectionRadius = 10f; // This is the radius in which the enemy will start following the player when entered
    [Range(0f, 50f)]public float stoppingDistance = 1f; // This is the distance at which the enemy will stop moving towards the player, it will still face the player though

    [Header("Patrol Stats")]
    public Transform[] PatrolPoints;
    private int CurrentPatrolIndex = 0;
    public float returnSpeedMultiplier = 1.2f;


    [Header("Private Variables")]
    private Transform player; // The Players Transform
    private Rigidbody rb; // This is the Enemy's rigidbody
    public bool chasingPlayer = false;
    public bool overrideToPatrol = false;
    private bool isCoolingDown = false;
    public float WarhornCooldown = 2f; // This is the cooldown for the warhorn ability, which overrides the patrol to chase the player

    [Header("Floating Settings")]
    public float minHeight = 5f;
    public float groundCheckDistance = 5f;
    public bool isYFrozen = false; // Whether the enemy's Y position is frozen or not
    public float stopDistance = 5f; // Distance to stop moving towards the player or patrol point


    [Header("Shooting Settings")]
    public ParticleSystem EnemyShot; // This is the particle system that will be used to show the enemy shooting at the player
    private float shootTimer = 0f;
    public GameObject projectilePrefab;
    public float ShootCooldown = 1f; // This is the time between shots when the enemy is shooting at the player
    public Transform firePoint;
    [SerializeField] float ShotPower;

    void Start()
    {

        //-----------------------

        // Gets the players RigidBody, and the freezes its X and Z rotation in order to keep the enemy upright.

        rb = GetComponent<Rigidbody>();
        rb.useGravity = false;
        rb.constraints = RigidbodyConstraints.FreezeRotationX;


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

        //-----------------------

        if (player == null) return; // If theres no player, dont run any code.

        Collider[] hits = Physics.OverlapSphere(transform.position, detectionRadius); // Overlap sphere from the position of the enemy with the detection radius.
        chasingPlayer = false; // Nothing has been done yet so the enemy isnt constantly chasing the player.

        //-----------------------

        // The chunk below checks all of the objects within the determined radius, and if any of them have the tag "Player" it will set chasingPlayer to true


        foreach (Collider hit in hits)
        {
            if (hit.CompareTag("Player"))
            {
                Vector3 enemyEyePosition = transform.position + Vector3.up * 1.5f;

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
            ShootTimer();
        }
        else
        {
            chasingPlayer = false;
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



    void ShootTimer()
    {
        shootTimer += Time.fixedDeltaTime; // Increments the shoot timer by the time since the last frame

        if (shootTimer >= ShootCooldown)
        {
            Shoot(); // Calls the Shoot function if the shoot timer is greater than or equal to the shoot cooldown
            shootTimer = 0f; // Resets the shoot timer
        }
    }


    void Shoot()
    {
        Debug.Log("Pew! Enemy shoots.");
        if (EnemyShot != null)
        {
            GameObject projectile = Instantiate(projectilePrefab, firePoint.position, firePoint.rotation);
            Rigidbody rb = projectile.GetComponent<Rigidbody>();
            if (rb != null)
            {
                rb.linearVelocity = firePoint.forward * ShotPower;
            }

            EnemyShot.Play();
        }
    }



    // This is used to draw the detection radius in the editor, and the patrol points if they are assigned.

    IEnumerator Cooldown(float cooldownTime)
    {
        isCoolingDown = true; // Set the cooldown flag to true
        yield return new WaitForSeconds(cooldownTime); // Wait for the specified cooldown time
        isCoolingDown = false; // Reset the cooldown flag after waiting
        overrideToPatrol = false; // Reset the override to patrol after the cooldown
    }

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





}
