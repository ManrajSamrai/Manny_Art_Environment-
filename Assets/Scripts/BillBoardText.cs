// -----------------------------------------------------------------------------
// File: EnemyScript
// Author: Joshua Byrne
// Contributors: [Everyone who's made modifications to this script]
//
// - Josh Byrne
// - Scott Tinsley
//
// Created: 30/05/2025
//
// Description: This is just for the timer text on the hatching eggs, so that it always faces the camera.
// 
// Unity Version: [6000.0.50f1 Hopefully this is the version you're on]
// Project: [Lost Realms]
// 
// Date last modified: [The date the last changes were made to this script, again in DD/MM/YY format]
//  10/06/2025 
//  16/06/2025
//
// Last modified by: [If you're the last person to modify this script, put your name here and update the date above.]
// - Josh

using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BillBoardText : MonoBehaviour
{
    public Transform cameraTransform; // Reference to the camera

    void Start()
    {
        if (cameraTransform == null)
        {
            cameraTransform = Camera.main.transform; // Use the main camera if not assigned
        }
    }

    void Update()
    {
        // Make the text face the camera
        Vector3 lookAtPosition = transform.position - cameraTransform.position; // Inverted direction

        transform.rotation = Quaternion.LookRotation(lookAtPosition);
    }
}
