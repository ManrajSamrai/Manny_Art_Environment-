// -----------------------------------------------------------------------------
// File: VenusJaw
// Author: Joshua Byrne
// Contributors: [Everyone who's made modifications to this script]
//
// - Josh Byrne
//
// Created: 09/06/2025
//
// Description: This is the the script that causes the two sides of the venus fly trap to close in on each other squishing the player. 
// 
// Unity Version: [6000.0.50f1 Hopefully this is the version you're on]
// Project: [Lost Realms]
// 
// Date last modified: [The date the last changes were made to this script, again in DD/MM/YY format]
//
//  09/06/2025
//
// Last modified by: [If you're the last person to modify this script, put your name here and update the date above.]
//
// - Josh

using System.ComponentModel;
using UnityEngine;

public class VenusJaw : MonoBehaviour
{

    public Transform pivotPoint;

    public float maxAngle = 45f; // The maximum angle the trap can rotate towards the player
    public float rotationSpeed = 5f; // The speed at which the Venus Trap rotates towards the player

    public bool flipRotation = false;

    public bool isClosing = false; // Flag to check if the trap is currently closing
    public bool isOpening = false; // Flag to check if the trap is currently opening


    
    private float currentAngle;


    private VenusTrap venusTrap; // Reference to the VenusTrap script to check if the trap can close

    private void Start()
    {
        venusTrap = GetComponent<VenusTrap>(); // Get the VenusTrap component attached to the same GameObject
    }



    // Update is called once per frame

    //
    //
    //                  Update Function               
    //
    // This function is called once per frame, its used to check whether the trap is closing or opening.
    // If the trap is closing, it will rotate towards the maximum angle at the specified rotation speed.
    // If the trap is opening it will do the same in reverse!
    // Once it reaches the maximum angle, it will stop rotating.
    // 
    //


    void Update()
    {

        if (isClosing && currentAngle < maxAngle)
        {
            float rotationThisFrame = rotationSpeed * Time.deltaTime;

            currentAngle += rotationThisFrame;

            if (currentAngle > maxAngle)
            {
                currentAngle = maxAngle;
            }

            transform.parent.localRotation = Quaternion.Euler(currentAngle, 0, 0);


        }
        else if (isOpening && currentAngle > 0)
        {
            float rotationThisFrame = rotationSpeed * Time.deltaTime;

            currentAngle -= rotationThisFrame;

            if (currentAngle < 0)
            {
                currentAngle = 0;
            }

            
        }

        float finalAngle = flipRotation ? -currentAngle : currentAngle;
        transform.parent.localRotation = Quaternion.Euler(finalAngle, 0, 0);
    }
}
