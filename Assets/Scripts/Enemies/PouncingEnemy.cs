// -----------------------------------------------------------------------------
// File: PounceEnemy
// Author: Scott Tinsley
// Contributors: [Everyone who's made modifications to this script]
//
// - Scott Tinsley
//
// Created: 09/06/2025
//
// Description: This enemy stays still until the chracter gets too close and then it pounces.
// 
// Unity Version: [6000.0.50f1 Hopefully this is the version you're on]
// Project: [Lost Realms]
// 
// Date last modified: [The date the last changes were made to this script, again in DD/MM/YY format]
//  09/06/2025 
//  23/06/2025
//
//
// Last modified by: [If you're the last person to modify this script, put your name here and update the date above.]
//
// - Scott tinsley

using UnityEngine;
using System.Collections;

[RequireComponent(typeof(Rigidbody))]
public class PouncingEnemy : MonoBehaviour
{
    [Range(0f, 100f)][SerializeField] float detectionRange = 10f; //The red circle to see when it attacks the player
    [SerializeField] float jumpForce = 10f; //How powerfull the jump
    [SerializeField] float returnSpeed = 2f; //How quick it floats back
    [SerializeField] float waitTime = 3f; //Delay before attacking again

    private Vector3 originalPosition;
    private Rigidbody rb;
    private bool isMoving = false;
    private bool returning = false;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        originalPosition = transform.position; //Get and save original position
        StartCoroutine(JumpRoutine()); //Start the sequence to attack
    }

    IEnumerator JumpRoutine()
    {
        while (true)
        {
            GameObject player = GameObject.FindGameObjectWithTag("Player"); //Find player

            if (player != null && !isMoving && !returning) //Only attack if its back in its original position and not returning or moving
            {
                float distance = Vector3.Distance(transform.position, player.transform.position);
                if (distance <= detectionRange) //If the okayer is close enough attack
                {
                    isMoving = true;

                    Vector3 targetPosition = player.transform.position; //Finds the players position and attacks it
                    Vector3 direction = targetPosition - transform.position;

                    direction.y += 2f; //Making the enemy go higher not just along the ground

                    rb.AddForce(direction.normalized * jumpForce, ForceMode.Impulse); //Push the enemy towards the player

                    yield return new WaitUntil(() => rb.linearVelocity.magnitude < 0.1f);
                    yield return new WaitForSeconds(0.5f);

                    StartCoroutine(ReturnToOrigin()); //Once the enemy has attacked start the sequence to return to original position
                }
            }

            yield return null;
        }
    }

    IEnumerator ReturnToOrigin()
    {
        returning = true;

        //rb.isKinematic = true; //Turn of iskinematic so that the player returns to position no matter what
        while (Vector3.Distance(transform.position, originalPosition) > 0.01f)
        {
            transform.position = Vector3.MoveTowards(transform.position, originalPosition, returnSpeed * Time.deltaTime); //Moves slowly back to where it started
            yield return null;
        }

        transform.position = originalPosition; //Move to original positon
        //rb.isKinematic = false;

        yield return new WaitForSeconds(waitTime); //Now wait
        isMoving = false;
        returning = false;
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, detectionRange); //Draws a rec circle so developer is awear of detection range
    }
}