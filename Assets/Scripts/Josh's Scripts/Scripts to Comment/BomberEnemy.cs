// -----------------------------------------------------------------------------
// File: BomberEnemy
// Author: Joshua Byrne
// Contributors: [Everyone who's made modifications to this script]
//
// - Josh Byrne
//
//
// Created: 08/07/2025
//
// Description: This is the Bomber Enemy Script, which will control the movement of the Bomber enemy
// 
// Unity Version: [6000.0.50f1 Hopefully this is the version you're on]
// Project: [Lost Realms]
// 
// Date last modified: [The date the last changes were made to this script, again in DD/MM/YY format]
//  08/07/2025 
//  
//
//
// Last modified by: [If you're the last person to modify this script, put your name here and update the date above.]
//
// - Josh



using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BomberEnemy : MonoBehaviour
{
    [Header("Enemy Stats")]
    public float moveSpeed = 5f; // The movement speed of the enemy
    public float rotationSpeed = 5f; // The rotation speed of the enemy
    public GameObject bombPrefab; // Assign the bomb prefab in the inspector
    

    [Header("Patrol Stats")]
    public Transform[] PatrolPoints; // Array of Transforms called PatrolPoints
    private int CurrentPatrolIndex = 0; // Which current patrol point the enemy is looking at

    [Header("Floating Settings")]
    public float minHeight = 0f; // minimum height
    public float groundCheckDistance = 0f; // ground check distance

    [Header("Private Variables")]
    private Rigidbody rb; // The Enemies RigidBody
    public Transform bombSpawn; // Bomb Spawn Location


    //
    //
    //                  Start Function               
    //
    //
    // We first Get the rigidbody for the enemy and set it to rb
    // then we disable the gravity for the enemy, and disable the rotation on the X and Z axis.
    // we also just do a quick debug check if theres no patrol points assigned
    // it'll just let the devs know nothign is assigned
    //

    void Start()
    {
        rb = GetComponent<Rigidbody>(); // Get the Enemies RigidBody
        rb.useGravity = false; // Turn off the gravity for the bomber enemy
        rb.constraints = RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ; // freeze the rotation for 

        if (PatrolPoints.Length == 0)
        {
            Debug.LogWarning("No Patrol Points Assigned :(");
        }
    }


    //
    //
    //                  Fixed Update Function               
    //
    //
    // This just calls the Patrol function every fixed update
    //

    void FixedUpdate()
    {
        Patrol();
    }

    //
    //
    //                  Patrol Function               
    //
    //
    // This is the Patrol function, which will handle the movement of the Bomber Enemy
    // It will move towards the current patrol point, and if it reaches the patrol point, it will move to the next one.
    // We do this by checking if there are any patrol points assigned, and if so, we get the current patrol target.
    // We then check if the distance between the enemy and the patrol target is less than 0.5f, if so, we move to the next patrol point.
    // If the distance is greater than 0.5f, we move towards the patrol target.
    // We call the MoveTowards function to move the enemy towards the patrol target's position.
    //

    public void Patrol()
    {
        if (PatrolPoints.Length == 0) return; // If there are no patrol points, return

        Transform patrolTarget = PatrolPoints[CurrentPatrolIndex]; // Get the current patrol target

        if (Vector3.Distance(transform.position, patrolTarget.position) < 0.5f) // If the distance to the patrol target is less than 0.5f
            CurrentPatrolIndex = (CurrentPatrolIndex + 1) % PatrolPoints.Length; // Move to the next patrol point

        MoveTowards(patrolTarget.position); // Move towards the patrol target's position
    }


    //
    //
    //                  Move Towards Function               
    //
    //
    // We first find the direction to the target by subtracting the enemy's position from the target's position and normalizing it.
    // We then check if there is ground below the enemy using a raycast, and if so, we check the distance to the ground.
    // If the distance to the ground is less than the minimum height and the direction is downwards, we set the direction's y component to 0.5f.
    // Finally, we set the enemy's linear velocity to the direction multiplied by the move speed, and call the FaceDirection function to face the direction of movement.
    //

    public void MoveTowards(Vector3 target) 
    {
        Vector3 direction = (target - transform.position).normalized; // Find the direction to the target

        if (Physics.Raycast(transform.position, Vector3.down, out RaycastHit hit, groundCheckDistance)) // Check if there is ground below the enemy
        {
            float distanceToGround = hit.distance; // Get the distance to the ground
            if (distanceToGround < minHeight && direction.y < 0) // If the distance to the ground is less than the minimum height and the direction is downwards
            {
                direction.y = 0.5f; // Set the direction's y component to 0.5f to make the enemy float
            }
        }

        rb.linearVelocity = direction * moveSpeed; // Set the enemy's linear velocity to the direction multiplied by the move speed

        FaceDirection(direction); // Call the FaceDirection function to face the direction of movement
    }


    //
    //
    //                  Face Direction Function               
    //
    //
    // We first check if the direction is not zero, and if so, we calculate the target rotation using Quaternion.LookRotation.
    // We then use Quaternion.Slerp to smoothly rotate the enemy towards the target rotation based on the rotation speed and fixed delta time.
    //

    public void FaceDirection(Vector3 direction)
    {
        if (direction != Vector3.zero) // If the direction is not zero, we can face the direction
        {
            Quaternion TargetRotation = Quaternion.LookRotation(direction, Vector3.up); // Calculate the target rotation based on the direction
            rb.rotation = Quaternion.Slerp(rb.rotation, TargetRotation, Time.fixedDeltaTime * rotationSpeed); // Smoothly rotate the enemy towards the target rotation
        }
    }

    //
    //
    //                  Drop Bomb Function               
    //
    //
    // We first create a rotation for the bomb, which is set to Quaternion.Euler(0f, 0f, 0f).
    // Then we instantiate the bomb prefab at the bomb spawn position with the rotation.
    // Finally, we log a message to the console to indicate that the bomb has been dropped.
    //

    public void DropBomb()
    {
        Quaternion rotation = Quaternion.Euler(0f, 0f, 0f); // Create a rotation for the bomb
        Instantiate(bombPrefab, bombSpawn.position, rotation ); // Instantiate the bomb prefab at the bomb spawn position with the rotation


        Debug.Log("Bomb Dropped!"); 
    }

    void OnDrawGizmosSelected()
    {
        if (PatrolPoints != null)
        {
            Gizmos.color = Color.green;
            foreach (Transform point in PatrolPoints)
            {
                if (point != null)
                    Gizmos.DrawWireSphere(point.position, 0.3f);
            }
        }

        Gizmos.color = Color.yellow;
        Gizmos.DrawLine(transform.position, transform.position + Vector3.down * groundCheckDistance);
    }
}
