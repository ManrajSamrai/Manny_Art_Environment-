// -----------------------------------------------------------------------------
// File: DPAD ONLY SCRIPT
// Author: Joshua Byrne
// Contributors: [Everyone who's made modifications to this script]
//
// - Josh Byrne
//
//
// Created: 01/08/2025
//
// Description: This is the script that sets the UI to only use the D-Pad for navigation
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
using UnityEngine.InputSystem;

public class DisableJoystickUI : MonoBehaviour
{
    public InputActionAsset inputActions; // Reference to the InputActionAsset containing the UI actions

    //
    //
    //                Start Function               
    //
    //
    // We first Set the current selected button to the EventSystem's current selected GameObject.
    // If the current selected button is different from the last selected button,
    // we reset the last selected button's scale to the default scale.
    // Then we set the new selected button's scale to the selected scale.
    //

    void Start()
    {
        var navigateAction = inputActions.FindActionMap("UI").FindAction("Navigate"); // Find the Navigate action in the UI action map

        for (int i = 0; i < navigateAction.bindings.Count; i++) // Loop through all bindings of the Navigate action
        {
            if (navigateAction.bindings[i].path.Contains("leftStick")) // If the binding path contains "leftStick"
            { 
                 navigateAction.ChangeBinding(i).Erase(); // Disable the left stick navigation by erasing the binding
                                                             // This will prevent the left stick from navigating the UI
                 Debug.Log("Disabled left stick navigation for UI.");
            }
        }
    }
}
