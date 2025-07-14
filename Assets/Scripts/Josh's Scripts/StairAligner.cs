// -----------------------------------------------------------------------------
// File: StairAligner
// Author: Joshua Byrne
// Contributors: [Everyone who's made modifications to this script]
//
// - Josh Byrne
//
// Created: 25/05/2025
//
// Description: Automatically aligns stair step objects in local space using a 
// configurable spacing offset. Filters children by "Steps" tag.
//
// Unity Version: [6000.0.50f1 Hopefully this is the version you're on]
// Project: [Lost Realms]
// 
// Date last modified: 30/06/2025
//
// Last modified by: Josh


using UnityEngine;
using System.Collections.Generic;

public class StairAligner : MonoBehaviour
{
    public List<GameObject> stairSteps = new List<GameObject>(); // List of stair step GameObjects
    public Vector3 spacingOffset = new Vector3(0, 0.847f, -1.812f); // Offset between steps


    //
    //
    //                  Start Function               
    //
    //
    // This function clears the stairSteps list, then loops through all children of the StairAligner object.
    // It checks if each child has the tag "Steps" and adds it to the stairSteps list.
    // After populating the list, it calls AlignStairs() to position each step based on the spacing offset.
    //



    void Start()
    {
        stairSteps.Clear();

        // Add only children with the tag "Steps"
        for (int i = 0; i < transform.childCount; i++)
        {
            GameObject child = transform.GetChild(i).gameObject;
            if (child.CompareTag("Steps"))
            {
                stairSteps.Add(child);
            }
        }

        AlignStairs();
    }

    //
    //
    //                  AlignStairs Control               
    //
    //
    // First we define the first position as 0,0,0 in local space.
    // Then we loop through each step in the stairSteps list and position it at the startPosition plus
    // the spacing offset multiplied by the index of the step.
    //

    public void AlignStairs()
    {
        Vector3 startPosition = Vector3.zero; // Start relative to this object’s local position (localPosition 0,0,0)

        for (int i = 0; i < stairSteps.Count; i++)
        {
            // Position each step at offset * i from the startPosition (local space)
            stairSteps[i].transform.localPosition = startPosition + (spacingOffset * i);
        }
    }
}
