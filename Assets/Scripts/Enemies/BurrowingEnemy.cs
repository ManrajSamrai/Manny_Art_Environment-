// -----------------------------------------------------------------------------
// File: BurrowingEnemy
// Author: Scott Tinsley
// Contributors: [Everyone who's made modifications to this script]
//
// - Scott Tinsley
//
// Created: 17/06/2025
//
// Description: This is the same as a static ranged enemy all this script dose is checks if the player is within a radius if they are
//              it move the enemy into the ground using a variable that can adjust how far into the ground they go it also disabled the
//              static ranged script so it dosent shoot underground. 
// 
// Unity Version: [6000.0.50f1 Hopefully this is the version you're on]
// Project: [Lost Realms]
// 
// Date last modified: [The date the last changes were made to this script, again in DD/MM/YY format]
//  17/06/2025 
//
//
// Last modified by: [If you're the last person to modify this script, put your name here and update the date above.]
//
// - Scott tinsley

using UnityEngine;

public class EnemyBurrowBehaviour : MonoBehaviour
{
    [Header("Burrow Settings")]
    [SerializeField] float burrowDistance = 2f; //How far down the enemy burrows
    [SerializeField] float burrowTriggerRadius = 3f; //How close the player needs to be before the enemy starts burrowing
    [SerializeField] float burrowSpeed = 5f; //How fast the enemy burrows

    private Transform player;
    private Vector3 startPosition;
    private Vector3 burrowedPosition;
    private bool isBurrowed = false;
    private StaticRangedEnemy rangedScript;

    void Start()
    {
        startPosition = transform.position;
        burrowedPosition = startPosition - new Vector3(0, burrowDistance, 0);

        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
            player = playerObj.transform;
    }

    private void OnValidate()
    {
        if (rangedScript == null)
        {
            Debug.Log("BurrowingEnemy - RangedStaticEnemy script is not assigned"); //Lets the developers know if this variable is not assigned
        }
    }

    void Update()
    {
        if (player == null) return;

        float distance = Vector3.Distance(transform.position, player.position);

        if (distance <= burrowTriggerRadius && !isBurrowed)
        {
            isBurrowed = true;
        }
        else if (distance > burrowTriggerRadius && isBurrowed)
        {
            isBurrowed = false;
        }

        Vector3 targetPosition = isBurrowed ? burrowedPosition : startPosition; //Saves the original possition compared to when it burrows
        transform.position = Vector3.Lerp(transform.position, targetPosition, Time.deltaTime * burrowSpeed);

        if (rangedScript != null)
        {
            rangedScript.enabled = !isBurrowed; //Enables the rangedshooter if is burroed is not close
        }
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.blue;
        Gizmos.DrawWireSphere(transform.position, burrowTriggerRadius); //Visualise how close until it burrows
    }
}

