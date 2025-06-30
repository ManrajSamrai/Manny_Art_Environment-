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
//
// Last modified by: Josh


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
    [SerializeField] private List<GameObject> StepList = new List<GameObject>();
    [SerializeField] public GameObject SlidePlayer;
    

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

   
    }

    void FixedUpdate()
    {
        if (slideSwitch && !TrapTriggered)
        {
            TrapTriggered = true;
            ActivateStairs();
        }
    }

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

        SlidePlayer.AddComponent<StopPlayer>();
        

        StopPlayer playerStop = SlidePlayer.GetComponent<StopPlayer>();
        

        playerStop.SlideEffect = 650f; // Set the slide effect value

       

        Debug.Log("Stairs Activated");
    }

    public void ReActivateStairs()
    {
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
        



        TrapTriggered = false;
        stairsActivated = false;
    }
}
