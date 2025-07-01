// -----------------------------------------------------------------------------
// File: StopPlayer
// Author: Joshua Byrne
// Contributors: [Everyone who's made modifications to this script]
//
// - Josh Byrne
//
// Created: 30/05/2025
//
// Description: Controls temporary gravity modification when player interacts
// with sliding stairs. Used to increase or reset gravity dynamically.
//
// Unity Version: [6000.0.50f1 Hopefully this is the version you're on]
// Project: [Lost Realms]
// 
// Date last modified: 30/06/2025
//
// Last modified by: Josh


using System.Collections;
using Unity.VisualScripting;
using UnityEngine;

public class StopPlayer : MonoBehaviour
{
    
    public float SlideEffect = 50f; // Adjust the slide effect value as needed


    private Rigidbody_Player_Controller playerController;

    private float previousGravity;

    [SerializeField]public bool isPlayerOnStairs = false; // Track if the player is currently on the stairs



    // 
    //                                                              
    //         Start Function                       
    //                                                              
    //
    // This function is called at the start of the script. It finds the player object 
    // by its tag, checks if the player's collider intersects with the stairs' collider,
    // and if so, increases the gravity for the player and freezes their controls.
    // This is so that the player cannot move while on the stairs, preventing any unintended movement
    // and potential unwanted effects.
    //


    private void Start()
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            playerController = player.GetComponent<Rigidbody_Player_Controller>();
            if (playerController != null)
            {
                previousGravity = playerController.Gravity; // safe now

                Collider myCollider = GetComponent<Collider>();
                Collider playerCollider = player.GetComponent<Collider>();

                if (myCollider.bounds.Intersects(playerCollider.bounds))
                {
                    IncreaseGravity();
                    playerController.FreezeControls();
                    isPlayerOnStairs = true; // Set the flag to true when player is on stairs
                }
                else
                {
                    return; // Exit if the player is not on the stairs
                }
            }
            else
            {
                Debug.LogError("PlayerController component not found on Player!");
            }
        }
        else
        {
            Debug.LogError("Player object with tag 'Player' not found!");
        }
    }


    // 
    //                                                               
    //                     Collision Enter Control                        
    //                                                               
    //                                                               
    // The function below is used to find the player, then increase the gravity,
    // Double checks for the player and then grabs the Controller component, in which
    // we then freeze the controls to prevent player movement while on the stairs.
    //



    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {

            isPlayerOnStairs = true; // Set the flag to true when player is on stairs
            IncreaseGravity();


            playerController.FreezeControls();
        }


    }

    // 
    //                                                                
    //                  Collision Exit Control                  
    //                                                               
    //                                                               
    // This  function is called when the player exits the collision with the stairs.
    // It finds the player by Tag, resets the gravity, and then finds the player controller.
    // after this it resumes the controls for the player, allowing them to move freely again.
    //


    private void OnCollisionExit(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            isPlayerOnStairs = false; // Set the flag to true when player is on stairs
            ResetGravity();
            playerController.ResumeControls();
        }
    }



    //
    //
    //                  Gravity Increase Control               
    //
    //
    // This function increases the gravity of the player by finding the player object
    // by its tag, then accessing the Rigidbody_Player_Controller component to set the gravity
    // to the specified SlideEffect value. This is used to simulate a sliding effect when the player
    // interacts with the stairs, making it feel more realistic and preventing the player from floating or moving too freely.
    //

    public void IncreaseGravity()
    {
        playerController.Gravity = SlideEffect;
    }

    //
    //
    //                  Gravity Reset Control               
    //
    //
    // This function resets the gravity of the player by finding the player object
    // by its tag, then accessing the Rigidbody_Player_Controller component to set the gravity
    // to the specified previousGravity value. This is used to reset the players gravity when
    // the player leaves the stairs, allowing them to move freely again without the increased gravity effect.
    //



    public void ResetGravity()
    {
        playerController.Gravity = previousGravity;
    }

    


}
