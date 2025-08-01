// -----------------------------------------------------------------------------
// File: Fail Safe
// Author: Joshua Byrne
// Contributors: [Everyone who's made modifications to this script]
//
// - Josh Byrne
//
//
// Created: 01/08/2025
//
// Description: This is a script that is used as a fail safe for the Slide Stairs.
// 
// Unity Version: [6000.0.50f1 Hopefully this is the version you're on]
// Project: [Lost Realms]
// 
// Date last modified: [The date the last changes were made to this script, again in DD/MM/YY format]
//  01/08/2025 
//  
//
//
// Last modified by: [If you're the last person to modify this script, put your name here and update the date above.]
//
// - Josh

using Unity.VisualScripting;
using UnityEngine;

public class FailSafe : MonoBehaviour
{


    [SerializeField] private Rigidbody_Player_Controller playerController; // Reference to the player's controller script
    public bool playerInside = false; // Flag to check if the player is inside the trigger



    //
    //
    //                Start Function               
    //
    //
    // We first find the player controller in the scene and assign it to the playerController variable.
    //

    private void Start()
    {
        playerController = GameObject.FindGameObjectWithTag("Player").GetComponent<Rigidbody_Player_Controller>(); // Find the player controller in the scene
    }

    //
    //
    //                OnTrigger Enter Function               
    //
    //
    // We check if the object that entered the trigger is tagged as "Player".
    // If it is, we set the playerInside flag to true.
    //

    private void OnTriggerEnter(Collider other) 
    {
        if (other.CompareTag("Player")) // Check if the object that entered the trigger is tagged as "Player"
        {
            playerInside = true; // Set the playerInside flag to true
        }
    }


    //
    //
    //                OnTrigger Exit Function               
    //
    //
    // We check if the object that entered the trigger is tagged as "Player".
    // If it is, we set the playerInside flag to false and reset the player's gravity to a safe value.
    //

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player")) // Check if the object that exited the trigger is tagged as "Player"
        {
            playerInside = false; // Set the playerInside flag to false
            playerController.Gravity = 50f; // Reset the player's gravity to a safe value
        }
    }

    //
    //
    //                Update Function               
    //
    //
    // If the player is inside the trigger, we call ResumeMoving to ensure the player can move again.
    // We also check if the player's input is enabled and if the gravity is not set to a safe value,
    // and if so, we call ResumeMoving to ensure the player can move again.
    //

    private void Update()
    {
        if (playerInside) // Check if the player is inside the trigger
        {
            ResumeMoving(); // Ensure the player can move again

            if (!playerController._inputEnabled) // Check if the player's input is enabled
            {
                ResumeMoving(); // Ensure the player can move again
            }

            if (playerController.Gravity != 50f) // Check if the player's gravity is not set to a safe value
            {
                ResumeMoving(); // Ensure the player can move again
            }

        }


    }

    //
    //
    //                Resume Moving Function               
    //
    //
    // We resume the player's controls and reset the gravity to a safe value.
    //

    public void ResumeMoving()
    {
        playerController.ResumeControls(); // Ensure controls are resumed
        playerController.Gravity = 50f; // Reset gravity to a safe value
    }
}
