// -----------------------------------------------------------------------------
// File: StairController
// Author: Joshua Byrne
// Contributors: [Everyone who's made modifications to this script]
//
// - Josh Byrne
//
//
// Created: 24/06/2025
//
// Description: This is the controller for the stairs trap that triggers when the stairs are triggered
// 
// Unity Version: [6000.0.50f1 Hopefully this is the version you're on]
// Project: [Lost Realms]
// 
// Date last modified: [The date the last changes were made to this script, again in DD/MM/YY format]
//  24/06/2025 
// 
//
//
// Last modified by: [If you're the last person to modify this script, put your name here and update the date above.]
//
// - Josh




using NUnit.Framework;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StairController : MonoBehaviour
{
    [Header("Stair Settings")]
    public bool CanTrigger = true;
    private bool TrapTriggered = false;
    public bool slideSwitch = false;
    public bool stairsActivated = false;
    

    [Header("Page Settings")]
    public GameObject leftPage;
    [SerializeField]private List<GameObject> StepList;
    

    private VibrateScript stepVibrate;
    
    private StairSteps leftJaw;
    private StairSteps rightJaw;

    

    private Rigidbody_Player_Controller player;

    void Start()
    {

    }

    void FixedUpdate()
    {
        // Enable slideswitch in other script

        if (slideSwitch && !TrapTriggered)
        {
            TrapTriggered = true;
            ActivateStairs(); // Activates the stairs trap
            
        }
        
    }



    public void ActivateStairs()
    {
        foreach (GameObject obj in StepList)
        {
            StairSteps stairSteps = obj.GetComponent<StairSteps>();
            if (stairSteps != null)
            {
                stairSteps.isClosing = true; // Start closing the stairs
                stairSteps.isOpening = false; // Ensure opening is false
            }
        }

        stairsActivated = true; // Set the stairs as activated



        Debug.Log("Stairs Activated");
    }

    public void ReActivateStairs()
    {
        foreach (GameObject obj in StepList)
        {
            StairSteps stairSteps = obj.GetComponent<StairSteps>();
            if (stairSteps != null)
            {
                stairSteps.isClosing = false; // Start closing the stairs
                stairSteps.isOpening = true; // Ensure opening is false
            }
        }
        Debug.Log("Stairs Re-Activated");
        TrapTriggered = false;
        stairsActivated = false; // Reset the stairs activation state
    }

   
}
