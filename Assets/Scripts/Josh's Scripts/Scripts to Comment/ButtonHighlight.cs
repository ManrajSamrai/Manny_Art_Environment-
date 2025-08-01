// -----------------------------------------------------------------------------
// File: Button Highlight
// Author: Joshua Byrne
// Contributors: [Everyone who's made modifications to this script]
//
// - Josh Byrne
//
//
// Created: 01/08/2025
//
// Description: This is the script that highlights the selected button in the Clothing Store UI by scaling it up.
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

using UnityEngine;
using UnityEngine.EventSystems;

public class SelectedButtonTracker : MonoBehaviour
{
    private GameObject lastSelected; // The last selected button
    private Vector3 defaultScale = Vector3.one; // Default scale for buttons
    private Vector3 selectedScale = new Vector3(1.1f, 1.1f, 1f); // Scale for the selected button

    //
    //
    //                Update Function               
    //
    //
    // We first Set the current selected button to the EventSystem's current selected GameObject.
    // If the current selected button is different from the last selected button,
    // we reset the last selected button's scale to the default scale.
    // Then we set the new selected button's scale to the selected scale.
    //

    void Update()
    {
        GameObject current = EventSystem.current.currentSelectedGameObject; // Get the currently selected button from the EventSystem

        if (current != lastSelected) // Check if the current selected button is different from the last selected button
        {
            // Reset last selected button's scale
            if (lastSelected != null)
                lastSelected.transform.localScale = defaultScale;

            // Set new selected button's scale
            if (current != null)
                current.transform.localScale = selectedScale;

            lastSelected = current; // Update the last selected button to the current one
        }
    }
}
