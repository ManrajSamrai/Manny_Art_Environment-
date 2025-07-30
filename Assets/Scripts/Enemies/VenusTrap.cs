// -----------------------------------------------------------------------------
// File: VenusTrap
// Author: Joshua Byrne
// Contributors: [Everyone who's made modifications to this script]
//
// - Josh Byrne
<<<<<<< HEAD
//
=======
// - Alex Costin 
>>>>>>> Production
//
// Created: 09/06/2025
//
// Description: This is a venus fly trap script that closes after a few seconds of the player standing on it and can kill or disable to players movement temporarily.
// 
// Unity Version: [6000.0.50f1 Hopefully this is the version you're on]
// Project: [Lost Realms]
// 
//
// Date last modified: [The date the last changes were made to this script, again in DD/MM/YY format]
//  09/06/2025 
//  16/07/2025
//
//
// Last modified by: [If you're the last person to modify this script, put your name here and update the date above.]
//
<<<<<<< HEAD
// - Josh


=======
// - Alex Costin
// Contribution: [Alex Costin did sfx] 
>>>>>>> Production

using System.Collections;
using UnityEngine;

public class VenusTrap : MonoBehaviour
{
    [Header("Venus Settings")]
    [Range(0f, 5f)] public float detectionRadius; // The radius within which the trap can detect the player
    public bool CanTrigger = true; // Whether the trap can be triggered or not
    private bool TrapTriggered = false; // Whether or not the trap has BEEN triggered
    private bool PlayerinRange = false; // Whether or not the player is in range of the trap
    private Coroutine trapCoroutine = null; // Coroutine to handle the trap sequence

    [Header("Page Settings")]
    public GameObject leftPage; // The left Jaw of the Venus trap
    public GameObject rightPage; // The right Jaw of the Venus trap

    private VibrateScript leftVibrate; // Vibrate script for the left page
    private VibrateScript rightVibrate; // Vibrate script for the right page
    private VenusJaw leftJaw; // The left jaw of the Venus trap
    private VenusJaw rightJaw; // The right jaw of the Venus trap

    [Header("Timing Settings")]

    [Range(0f, 10f)] public int WarningSpeed; // The time before the trap starts vibrating
    [Range(0f, 10f)] public int AttackDelay; // The time before the trap starts closing
    [Range(0f, 10f)] public int PlayerHold; // The time the trap holds the player before opening again
    [Range(0f, 10f)] public float ResetTime; // The time before the trap resets and can be triggered again

<<<<<<< HEAD
    private Rigidbody_Player_Controller player; // Reference to the player controller script



    //------------------------------------------------------------------------------------------------------------------//


    //
    //
    //                  Start Function               
    //
    //
    // We first store the originalk position of the left and right pages, then disable their vibrate scripts.
    // Setting up the flytrap for use!
    //

=======
    private Rigidbody_Player_Controller player;


    private StudioEventEmitter _closeSound;



>>>>>>> Production
    void Start()
    {
        // Cache references
        if (leftPage != null)
        {
            leftVibrate = leftPage.GetComponent<VibrateScript>();
            leftJaw = leftPage.GetComponent<VenusJaw>();
            if (leftVibrate != null)
            {
                leftVibrate.StoreOriginalPosition(); // storing the original position of the left page
                leftVibrate.enabled = false; // disabling the vibrate script so it doesn't vibrate at the start
            }
        }

        if (rightPage != null)
        {
            rightVibrate = rightPage.GetComponent<VibrateScript>(); 
            rightJaw = rightPage.GetComponent<VenusJaw>();
            if (rightVibrate != null)
            {
                rightVibrate.StoreOriginalPosition(); // storing the original position of the right page
                rightVibrate.enabled = false; // disabling the vibrate script so it doesn't vibrate at the start
            }
        }
    }

    //
    //
    //                  Fixed Update Function               
    //
    //
    // First we check if the player is within the detection radius of the trap.
    // if the player is in the radius, we set playerDetected to true and get the player controller script.
    // If the player is detected and the trap has not been triggered, we set PlayerinRange to true and start the trap coroutine.
    // If the player is not detected and PlayerinRange is true, we set PlayerinRange to false and stop the trap coroutine if it is running.
    // We also reset the vibrate scripts and jaws to their original positions, and re-enable the player controller script.
    //


    void FixedUpdate()
    {
        bool playerDetected = false; // creating a bool to check if the player is detected



        Collider[] hits = Physics.OverlapSphere(transform.position, detectionRadius); // Creating an array of colliders that are within the detection radius of the trap
        foreach (Collider hit in hits) // Looping through each collider in the array
        {
            if (hit.CompareTag("Player")) // Checking if the collider has the tag "Player"
            {
                playerDetected = true; // If the player is detected, set playerDetected to true
                player = hit.gameObject.GetComponent<Rigidbody_Player_Controller>(); // Get the player controller script from the player object
                break; //Exit the loop if the player is detected
            }
        }


        if (playerDetected && !PlayerinRange && !TrapTriggered) // Checking if the player is detected, not already in range and the trap hasnt been triggered
        {
<<<<<<< HEAD
            PlayerinRange = true; // We then set PlayerinRange to true
=======
            PlayerinRange = true;
>>>>>>> Production

            if (trapCoroutine == null)
            {
                trapCoroutine = StartCoroutine(TriggerTrap()); // Start the trap coroutine if it is not already running
            }

        }

        if (!playerDetected && PlayerinRange) // If the player is not detected but was previously in range
        {
            PlayerinRange = false; // Set PlayerinRange to false

            if (trapCoroutine != null)
            {
                StopCoroutine(TriggerTrap()); // Stop the currently running trap coroutine
                trapCoroutine = null;

                // Optional: Reset any ongoing effects
                if (leftVibrate != null)
                {
                    leftVibrate.enabled = false; // Vibrate script is disabled
                    leftVibrate.ResetPosition(); // Reset the left page's position
                }

                if (rightVibrate != null)
                {
                    rightVibrate.enabled = false; // Vibrate script is disabled
                    rightVibrate.ResetPosition(); // Reset the left page's position
                }

                if (leftJaw != null)
                {
                    leftJaw.isClosing = false; // Set the left jaw to not closing
                    leftJaw.isOpening = true; // Set the left jaw to opening
                }

                if (rightJaw != null)
                {
                    rightJaw.isClosing = false; // Set the right jaw to not closing
                    rightJaw.isOpening = true; // Set the right jaw to opening
                }

                if (player != null)
                {
                    player.enabled = true; // Re-enable the player controller script
                    Rigidbody rb = player.GetComponent<Rigidbody>(); // Get the player's rigidbody component
                    if (rb != null) rb.isKinematic = false; // Set the rigidbody to not kinematic, allowing player movement again
                }

                Debug.Log("Trap stopped early - player left.");
            }
        }
    }



    //
    //
    //                  Trigger Trap Coroutine               
    //
    //
    // This is a coroutine that handles the trap's behavior when triggered.
    // It waits for a specified warning time, then vibrates the trap jaws.
    // After a delay, it checks if the player is still in range.
    // If the player is still in range, it closes the trap jaws and disables the player controller.
    // If the player is not in range, it opens the trap jaws and resets everything after a delay.
    // It also handles the trap's reset time before it can be triggered again.
    // 
    //


<<<<<<< HEAD
=======
    }
>>>>>>> Production

    IEnumerator TriggerTrap()
    {
        yield return new WaitForSeconds(WarningSpeed); //WarningSpeed

        if (leftVibrate != null) leftVibrate.enabled = true; // Vibrate script is enabled for the left page
        if (rightVibrate != null) rightVibrate.enabled = true; // Vibrate script is enabled for the right page

        Debug.Log("Is Vibrating");

        yield return new WaitForSeconds(AttackDelay); //AttackDelay

        if (leftVibrate != null)
        {
            leftVibrate.enabled = false; // Vibrate script is disabled for the left page
        }
        if (rightVibrate != null)
        {
            rightVibrate.enabled = false; // Vibrate script is disabled for the right page
        }

        Debug.Log("Is Closing");

        // Recheck if player is still inside the detection radius
        bool stillInRange = false;
        Collider[] hits = Physics.OverlapSphere(transform.position, detectionRadius); // Create array of all the colliders in the detection radius
        foreach (Collider hit in hits) // Loop through each collider in the array
        {
            if (hit.CompareTag("Player")) // Check if its the player
            {
                stillInRange = true; // set still in range to true
                break;
            }
        }

        if (stillInRange) // If the player is still in range
        {
            Debug.Log("Player still in trap range - activating trap.");

            if (leftJaw != null) 
            {
                leftJaw.isClosing = true; // Set the left jaw to closing
                leftJaw.isOpening = false; // Set the left jaw to not opening
            }

            if (rightJaw != null)
            {
                rightJaw.isClosing = true; // Set the right jaw to closing
                rightJaw.isOpening = false; // Set the right jaw to not opening
            }

            if (player != null)
            {
                player.enabled = false; // Disable the player controller script to prevent movement
                Rigidbody rb = player.GetComponent<Rigidbody>(); // Get the player's rigidbody component
                if (rb != null) rb.isKinematic = true; // Set the rigidbody to kinematic, preventing physics interactions

                //DAMAGEPLAYERHERE                           <------------------------------------------------------------
            }
        }
        else
        {

            if (leftJaw != null)
            {
                leftJaw.isClosing = true; // Set the left jaw to closing
                leftJaw.isOpening = false; // Set the left jaw to not opening
            }

            if (rightJaw != null)
            {
                rightJaw.isClosing = true; // Set the right jaw to closing
                rightJaw.isOpening = false; // Set the right jaw to not opening
            }

            yield return new WaitForSeconds(PlayerHold); //PlayerHold 


            Debug.Log("Is Opening");

            if (leftJaw != null)
            {
                leftJaw.isOpening = true; // Set the left jaw to opening
                leftJaw.isClosing = false; // Set the left jaw to not closing
            }

            if (rightJaw != null)
            {
                rightJaw.isOpening = true; // Set the right jaw to opening
                rightJaw.isClosing = false; // Set the right jaw to not closing
            } 

            yield return new WaitForSeconds(1f);

            if (leftVibrate != null) leftVibrate.ResetPosition(); // Reset the sition of the left page
            if (rightVibrate != null) rightVibrate.ResetPosition(); // Reset the position of the right page

            yield return new WaitForSeconds(ResetTime); //ResetTime

            Debug.Log("Player left before trap closed - trap did nothing.");
            TrapTriggered = false; // Reset the trap triggered state so it can be triggered again
            trapCoroutine = null; // Set the trap coroutine to null so it can be started again
            yield break; // exit coroutine early
        }



        yield return new WaitForSeconds(PlayerHold); //PlayerHold


        Debug.Log("Is Opening");

        if (leftJaw != null)
        {
            leftJaw.isOpening = true; // Set the left jaw to opening
            leftJaw.isClosing = false; // Set the left jaw to not closing
        }

        if (rightJaw != null)
        {
            rightJaw.isOpening = true; // Set the right jaw to opening
            rightJaw.isClosing = false; // Set the right jaw to not closing
        }

        player.enabled = true;
        player.GetComponent<Rigidbody>().isKinematic = false; // Re-enable the player controller script and set the rigidbody to not kinematic, allowing player movement again

        yield return new WaitForSeconds(1f);

        if (leftVibrate != null) leftVibrate.ResetPosition(); // Reset the position of the left page
        if (rightVibrate != null) rightVibrate.ResetPosition(); // Reset the position of the right page

        yield return new WaitForSeconds(ResetTime); //ResetTime

        TrapTriggered = false; // Reset the trap triggered state so it can be triggered again


        trapCoroutine = null; // Set the trap coroutine to null so it can be started again
        Debug.Log("Shit happened!");
    }

    private void OnDrawGizmos() // This just draws a wireframe of the radius in the Unity Editor
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, detectionRadius);
    }
<<<<<<< HEAD
=======


    // plays trap sound
    void PlayTrapSound()
    {

        if (_closeSound == null) { return; }
        _closeSound.Play();
    }
>>>>>>> Production
}
