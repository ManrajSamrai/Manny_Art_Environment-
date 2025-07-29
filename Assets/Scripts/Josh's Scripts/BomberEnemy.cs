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

    void FixedUpdate()
    {
        Patrol();
    }

    public void Patrol()
    {
        if (PatrolPoints.Length == 0) return;

        Transform patrolTarget = PatrolPoints[CurrentPatrolIndex];

        if (Vector3.Distance(transform.position, patrolTarget.position) < 0.5f)
            CurrentPatrolIndex = (CurrentPatrolIndex + 1) % PatrolPoints.Length;

        MoveTowards(patrolTarget.position);
    }

    public void MoveTowards(Vector3 target)
    {
        Vector3 direction = (target - transform.position).normalized;

        if (Physics.Raycast(transform.position, Vector3.down, out RaycastHit hit, groundCheckDistance))
        {
            float distanceToGround = hit.distance;
            if (distanceToGround < minHeight && direction.y < 0)
            {
                direction.y = 0.5f;
            }
        }

        rb.linearVelocity = direction * moveSpeed;

        FaceDirection(direction);
    }

    public void FaceDirection(Vector3 direction)
    {
        if (direction != Vector3.zero)
        {
            Quaternion TargetRotation = Quaternion.LookRotation(direction, Vector3.up);
            rb.rotation = Quaternion.Slerp(rb.rotation, TargetRotation, Time.fixedDeltaTime * rotationSpeed);
        }
    }

    public void DropBomb()
    {
        Quaternion rotation = Quaternion.Euler(0f, 0f, 0f);

        Instantiate(bombPrefab, bombSpawn.position, rotation );
        Debug.Log("Bomb Dropped!");
        // Instantiate bomb prefab, set its position, and apply force if needed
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
