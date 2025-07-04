// -----------------------------------------------------------------------------
// File: StairController
// Author: Joshua Byrne
// Contributors: [Everyone who's made modifications to this script]
//
// - Josh Byrne
//
// Created: 24/06/2025
//
// Description: Controls a trap stair mechanism that triggers sliding and movement 
// when activated. Includes stair animation logic and slide material adjustment.
//
// Unity Version: [6000.0.50f1 Hopefully this is the version you're on]
// Project: [Lost Realms]
// 
// Date last modified: 30/06/2025
// 01/07/2025 - Added re-activation timer and slide effect control
//
// Last modified by: Josh


using System.Collections.Generic;
using System.Collections;
using UnityEngine;
using UnityEngine.Rendering;

public class StairController : MonoBehaviour
{
    [Header("Stair Settings")]
    [SerializeField]public bool CanTrigger = true;
    [SerializeField] private bool TrapTriggered = false;
    [SerializeField] public bool slideSwitch = false;
    [SerializeField] public bool stairsActivated = false;
    [SerializeField][Range(0,60)]public float StairResetTimer = 5f; // Time to wait before reactivating stairs
    [SerializeField][Range(0,500)] public float SlideEffect = 450f; // Adjust the slide effect value as needed


    [Header("Page Settings")]
    [SerializeField] private List<GameObject> StepList = new List<GameObject>();
    [SerializeField] public GameObject SlidePlayer;


    




    //
    //
    //                  Start Function              
    //
    //
    // This function first clears the StepList, then loops through the children of the StairController object.
    // It then checks for the objects with the "Steps" tag and adds all of the children of these objects,
    // (grandchildren) to the StepList. it then looks for the "SlidePlayer" object and assigns it to the SlidePlayer variable.
    // After all of this we have to set the slideSwitch to true, TrapTriggered to true, and call ActivateStairs() to set up the stairs for use.
    //


    void Start()
    {
        StepList.Clear();

        // Loop over children (first level)
        for (int i = 0; i < transform.childCount; i++)
        {
            Transform firstLevelChild = transform.GetChild(i);

            if (firstLevelChild.CompareTag("Steps"))
            {
                // Add all grandchildren of this "Steps" child
                for (int j = 0; j < firstLevelChild.childCount; j++)
                {
                    GameObject grandchild = firstLevelChild.GetChild(j).gameObject;
                    StepList.Add(grandchild);
                }
            }

            if (firstLevelChild.CompareTag("SlidePlayer"))
            {
                SlidePlayer = firstLevelChild.gameObject;
            }

            
        }

        slideSwitch = true; // Initialize the switch to true
        TrapTriggered = true; // Initialize trap as triggered
        ActivateStairs(); // Activate stairs on start


    }


    //
    //
    //                  FixedUpdate Function               
    //
    //
    // This function checks if the slideSwitch is true and the trap has not been triggered yet.
    // if the switch is "switched" on and the trap has not been triggered, it sets TrapTriggered to true,
    // meaning the player has activated the switch and the trap is now active.
    // After this we then activate the stairs by calling ActivateStairs().
    //


    void FixedUpdate()
    {
        if (slideSwitch && !TrapTriggered)
        {
            TrapTriggered = true;
            ActivateStairs();
        }
    }


    //
    //
    //                  Activate Stairs Control               
    //
    //
    // This function first loops through the StepList, and for each StairSteps component found,
    // if the component is not null, it sets the isClosing to true and isOpening to false.
    // This effectively closes the stairs, making them ready for the player to slide down.
    // it then sets stairsActivated to true, which indicates that the stairs are now active.
    // We then change the physics material of the SlidePlayer's collider to disable friction,
    // allowing the player to slide down the stairs smoothly. as well as adding a StopPlayer component to the SlidePlayer object,
    // which will handle stopping the player when they reach the bottom of the stairs.
    // by increasing the SlideEffect value, we can control how fast the player slides down the stairs.
    // by now increasing the gravity, and lowering the friction we can force the player down the stairs.
    //


    public void ActivateStairs()
    {
        foreach (GameObject obj in StepList)
        {
            StairSteps stairStep = obj.GetComponent<StairSteps>();
            if (stairStep != null)
            {
                stairStep.isClosing = true;
                stairStep.isOpening = false;
            }
        }

        stairsActivated = true;

        PhysicsMaterial slideMaterial = SlidePlayer.GetComponent<Collider>().material;

        slideMaterial.dynamicFriction = 0f; // Disable friction
        slideMaterial.staticFriction = 0f; // Disable static friction
        slideMaterial.frictionCombine = PhysicsMaterialCombine.Minimum; // Set friction combine to minimum

        if (SlidePlayer.GetComponent<StopPlayer>() == null)
        {
            SlidePlayer.AddComponent<StopPlayer>();
        }

        StopPlayer playerStop = SlidePlayer.GetComponent<StopPlayer>();
       
        playerStop.SlideEffect = SlideEffect; // Set the slide effect value

        


        Debug.Log("Stairs Activated");
    }




    //
    //
    //                  ReActivate Stairs Control               
    //
    //
    // This function is used to re-activate the stairs after they have been closed.
    // It first resets the slideSwitch to false, indicating that the switch has been reset.
    // It then loops through the StepList, and for each StairSteps component found,
    // it sets the isClosing to false and isOpening to true, effectively opening the stairs again.
    // we then reset the slideMaterial's friction values to allow the player to walk onto the stairs,
    // without sliding down them.
    // After this we get the stop player component from the SlidePlayer object, and reset the gravity
    // to 50f, which is the default value for the player., and then we destroy the StopPlayer component,
    // This was done to fix a bug that was still activating the StopPlayer component even when it was disabled.
    // Finally, we start a coroutine to wait for the stairs to close before re-activating them again.
    // and then reset the TrapTriggered and stairsActivated variables to false, which will allow the player to re-trigger the trap again in the future.
    //





    public void ReActivateStairs()
    {
        slideSwitch = false; // Reset the switch

        foreach (GameObject obj in StepList)
        {
            StairSteps stairStep = obj.GetComponent<StairSteps>();
            if (stairStep != null)
            {
                stairStep.isClosing = false;
                stairStep.isOpening = true;
            }
        }

        Debug.Log("Stairs Re-Activated");

        PhysicsMaterial slideMaterial = SlidePlayer.GetComponent<Collider>().material;

        slideMaterial.dynamicFriction = 0.5f; // Disable friction
        slideMaterial.staticFriction = 0.5f; // Disable static friction
        slideMaterial.frictionCombine = PhysicsMaterialCombine.Maximum; // Set friction combine to minimum


        //SlidePlayer.GetComponent<StopPlayer>().ResetGravity();


        StopPlayer playerStop = SlidePlayer.GetComponent<StopPlayer>();
        playerStop.SlideEffect = 50f; // Set the slide effect value
        Destroy(SlidePlayer.GetComponent<StopPlayer>());


        StartCoroutine(WaitForStairsToClose()); // Start coroutine to wait for stairs to close
        

        TrapTriggered = false;
        stairsActivated = false;
    }


    //
    //
    //                  ReActivate Stairs Timer Control               
    //
    //
    // This is a simple timer that will wait for the specified StairResetTimer duration before re-activating the stairs.
    //

    IEnumerator WaitForStairsToClose()
    {
        
        yield return new WaitForSeconds(StairResetTimer); // Adjust the wait time as needed
        ActivateStairs();
    }


    
}
