// -----------------------------------------------------------------------------
// File: StaticRangedEnemy
// Author: Joshua Byrne
// Contributors: Joshua Byrne, Scott Tinsley
//
// - Josh Byrne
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
//  02/05/2025
//  16/06/2025
//  17/06/2025
//
//
// Last modified by: [If you're the last person to modify this script, put your name here and update the date above.]
//
// - Scott





using System.Collections;
using UnityEngine;

public class StaticRangedEnemy : MonoBehaviour
{

    [Header("Enemy Stats")]
    [SerializeField] float rotationSpeed = 5f; // This is how fast the enemy rotates towards the player when its in range
    [SerializeField] float detectionRadius = 10f; // This is the radius in which the enemy will start following the player when entered
    [SerializeField] float ShootCooldown = 1f; // This is the time between shots when the enemy is shooting at the player
    [SerializeField] Transform firePoint; //Sets the location of the turrent 
    [SerializeField] float ShotPower; //How powerful the shot it fired


    [Header("Private Variables")]
    private Transform player; // The Players Transform
    private Rigidbody rb; // This is the Enemy's rigidbody
    private bool AimingAtPlayer = false;
    public ParticleSystem EnemyShot; // This is the particle system that will be used to show the enemy shooting at the player
    private float shootTimer = 0f;
    public GameObject projectilePrefab; //The projectile you want to shoot can be changed



    void Start()
    {

        //-----------------------

        // Gets the players RigidBody, and the freezes its X and Z rotation in order to keep the enemy upright.

        rb = GetComponent<Rigidbody>();
        rb.constraints = RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ;

        if (firePoint == null)
        {
            Transform found = transform.Find("firepoint");
            if (found != null)
            {
                firePoint = found; //This is just ensuring that the firepoint is assigned to the prefab it should be anyways but is a extra protective step
            }

            else
            {
                Debug.Log("Firepoint on the static ranged enemy cannot be found please add a firepoint.");
            }
        }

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

    }

    void FixedUpdate()
    {

        

        //-----------------------

        if (player == null) return; // If theres no player, dont run any code.

        Collider[] hits = Physics.OverlapSphere(transform.position, detectionRadius); // Overlap sphere from the position of the enemy with the detection radius.
        AimingAtPlayer = false; // Nothing has been done yet so the enemy isnt constantly chasing the player.

        //-----------------------

        // The chunk below checks all of the objects within the determined radius, and if any of them have the tag "Player" it will set chasingPlayer to true


        foreach (Collider hit in hits)
        {
            if (hit.CompareTag("Player"))
            {
                Vector3 enemyEyePosition = transform.position + Vector3.up * 1.5f;

                if (!Physics.Linecast(enemyEyePosition, player.position, out RaycastHit hitInfo)) //This checks if a line can be drawn towards the player if not it stops shooting
                {
                    AimingAtPlayer = true;
                    break;
                }

                else if (hitInfo.collider.CompareTag("Player"))
                {
                    AimingAtPlayer = true;
                    break;
                }
            }
        }

        //-----------------------

        // We then check if AimingAtPlayer is true, and if it is we face the player and move towards them.
        // If not, we will patrol the assigned patrol points.

        if (AimingAtPlayer)
        {
            FacePlayer();
            ShootTimer(); // Calls the ShootTimer function to handle shooting at the player

        }
        else
        {
            AimingAtPlayer = false;
            shootTimer = 0f; // Resets the shoot timer if the player is not in range

        }

        //-----------------------
    }

   
    void FacePlayer()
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
                rb.linearVelocity = firePoint.forward * ShotPower; //Perpells the bullet forwards
            }

            EnemyShot.Play(); //Plays the partical affects for the shooting
        }
    }





















    //-----------------------

    // This is used to draw the detection radius in the editor, and the patrol points if they are assigned.


    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, detectionRadius);

        
    }




    //-----------------------
}

