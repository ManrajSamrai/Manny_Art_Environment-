// -----------------------------------------------------------------------------
// File: EnemyScript
// Author: Joshua Byrne
// Contributors: [Everyone who's made modifications to this script]
//
// - Josh Byrne
// - Scott Tinsley
// - Alex Costin
//
// Created: 30/05/2025
//
// Description: This is meant to detect the player, find its position, then move the enemy towards the player.
//              In addition, it will patrol between assigned points if the player is not in range.
//              If the Player leaves the radius after the enemy has started chasing it, the enemy will return to its patrol points.
// 
// Unity Version: [6000.0.50f1 Hopefully this is the version you're on]
// Project: [Lost Realms]
// 
// Date last modified: [The date the last changes were made to this script, again in DD/MM/YY format]
//  31/05/2025 
//  16/06/2025
//  24/06/2025
//  15/07/2025
//  21/07/2025
//  04/08/2025
//
// Last modified by: [If you're the last person to modify this script, put your name here and update the date above.]
// - Alex Costin
// Contribution: [Alex Costin did sfx] 

using UnityEngine;
using System.Collections;
using FMODUnity;

public class RollingEnemy : MonoBehaviour
{

    [Header("Enemy Stats")]
    public float moveSpeed = 5f; // This is the enemy's movement speed
    public float rotationSpeed = 5f; // This is how fast the enemy rotates towards the player when its in range
    public float detectionRadius = 10f; // This is the radius in which the enemy will start following the player when entered
    public float stoppingDistance = 1.5f; // This is the distance at which the enemy will stop moving towards the player
    public float WarhornCooldown = 2f; // This is the cooldown for the warhorn ability, which overrides the patrol to chase the player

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

    [Header("PlayerDamage")]
    [SerializeField] float laserlength = 1.5f;
    [SerializeField] float lasercooldown = 5f;
    private float lastlaserhittime = -999f;

    //sfx
    StudioEventEmitter _noticeSound;

    void Start()
    {
        //-----------------------

        // Gets the players RigidBody, and the freezes its X and Z rotation in order to keep the enemy upright.
        _noticeSound = GetComponent<StudioEventEmitter>();
        rb = GetComponent<Rigidbody>();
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
        if (overrideToPatrol && !isCoolingDown)
        {
            StartCoroutine(Cooldown(WarhornCooldown)); // Start the cooldown coroutine when overrideToPatrol is true
            isCoolingDown = true; // Set the cooldown flag to true
        }

        LaserCheck();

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
            FacePlayer();
            MoveTowards();
        }
        else
        {
            chasingPlayer = false;
            Patrol();
        }

        //-----------------------
    }

    // This is used to Move the enemy towards the player
    // It calculates the direction from the enemy to the player, normalizes it, and then multiplies it by the move speed.
    // Now includes stopping distance so the enemy doesn't get too close

    public void MoveTowards()
    {
        Vector3 direction = (player.position - transform.position);
        direction.y = 0f;

        if (direction.magnitude <= stoppingDistance) // Check if enemy is within stopping distance
        {

            rb.linearVelocity = Vector3.zero; // Stop moving
            return;
        }
        //PlayDetectedSound(false);


        direction.Normalize(); // Normalize direction after checking distance

        Vector3 velocity = direction * moveSpeed; // Calculates the velocity based on the direction and move speed

        velocity.y = rb.linearVelocity.y; // Preserve gravity

        rb.linearVelocity = velocity; // Apply the correct velocity   
    }

    public void Patrol()
    {
        //-----------------------

        if (PatrolPoints.Length == 0) return; // Checks if there are any Patrol Points assigned to the enemy, if not it returns until there are.

        Transform patrolTarget = PatrolPoints[CurrentPatrolIndex]; // Gets the current patrol point based on the CurrentPatrolIndex

        float distancetotarget = Vector3.Distance(transform.position, patrolTarget.position);

        if (distancetotarget < 0.3f)
        {

            CurrentPatrolIndex = (CurrentPatrolIndex + 1) % PatrolPoints.Length;
            return;
        }

        //-----------------------

        FaceTarget(patrolTarget.position);

        //-----------------------

        // The Code Below is reused from the MoveTowards function, but instead of moving towards the player it moves towards the patrol point.
        // See above for more information on how this works.

        Vector3 direction = (patrolTarget.position - transform.position);

        direction.Normalize();
        Vector3 velocity = direction * moveSpeed;
        velocity.y = rb.linearVelocity.y;
        rb.linearVelocity = velocity;

        //-----------------------
    }

    public void FacePlayer()
    {
        //-----------------------

        Vector3 direction = player.position - transform.position; // gets the direction from the enemy to the player
        direction.y = 0; // Sets the Y component to 0 to keep the enemy upright

        //-----------------------

        if (direction != Vector3.zero) // Checks if the direction is not zero to avoid errors when looking at the player
        {

            Quaternion TargetRotation = Quaternion.LookRotation(direction); // Creates a target rotation based on the direction to the player
            transform.rotation = Quaternion.Slerp(transform.rotation, TargetRotation, Time.deltaTime * rotationSpeed); // Smoothly rotates the enemy towards the player using Slerp
        }

        //-----------------------
    }

    //
    // For more info read above ^^^
    // The below function is used to face a target position, which is useful for the patrol points.
    // The main difference is the FacePlayer is for rotating towards the player, while this is for rotating towards a specific target position.
    // The below code is also just a reused version of the FacePlayer function, but it takes a Vector3 target instead of the player Transform.
    //

    public void FaceTarget(Vector3 target)
    {
        //-----------------------

        Vector3 direction = target - transform.position;
        direction.y = 0;

        //-----------------------

        if (direction.sqrMagnitude > 0.01f)
        {

            Quaternion targetRotation = Quaternion.LookRotation(direction);
            transform.rotation = Quaternion.RotateTowards(transform.rotation, targetRotation, rotationSpeed * Time.fixedDeltaTime * 100f);

        }

        //-----------------------
    }

    //-----------------------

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
                if (point != null)
                    Gizmos.DrawWireSphere(point.position, 0.3f);
        }
    }

    void LaserCheck()
    {
        if (Time.time - lastlaserhittime < lasercooldown) return;

        Vector3 origin = transform.position + Vector3.up * 0.1f;
        Vector3 direction = transform.forward;

        if (Physics.Raycast(origin, direction, out RaycastHit hit, laserlength))
        {
            //PlayDetectedSound(true);
            if (hit.collider.CompareTag("Player"))
            {
                hit.collider.gameObject.GetComponent<Player_Health>().PlayerTakeDamage();
                //DAMAGEPLAYERHERE

                lastlaserhittime = Time.time;
            }
        }
    }

    // Alex Costin did function
    void PlayDetectedSound(bool isPlaying) 
    {
        if(_noticeSound == null) {return;}

        if (isPlaying)
        {
            _noticeSound.Play();
            return;
        }
        _noticeSound.Stop();

    }
}
