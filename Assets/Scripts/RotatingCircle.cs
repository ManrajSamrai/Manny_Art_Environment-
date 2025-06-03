// -----------------------------------------------------------------------------
// File: RotatingPlank
// Author: Scott Tinsley
// Contributors: Joshua Byrne, Scott Tinsley
//
// - Josh Byrne
//
// Created: 03/06/2025
//
// Description: This script is meant to replicate a circle spinning puzzle part based on captin toads adventure. https://youtu.be/mt2iDQSly4E?t=518
// 
// Unity Version: [6000.0.37f1 Hopefully this is the version you're on]
// Project: [Lost Realms]
// 
// Date last modified: [The date the last changes were made to this script, again in DD/MM/YY format]
//  03/06/2025
//
//
// Last modified by: [If you're the last person to modify this script, put your name here and update the date above.]
//
// - Scott

using UnityEngine;
using System.Collections;

public class RotatingGround : MonoBehaviour
{
    [SerializeField] float rotationSpeed = 90f; // Degrees per second
    [SerializeField] Transform rotationCenter; // Assign the empty GameObject in the Inspector

    void Start()
    {
        StartCoroutine(RotateWithDelay());
    }

    IEnumerator RotateWithDelay()
    {
        while (true) // Loop to repeat rotation
        {
            float elapsedTime = 0f;

            while (elapsedTime < 1f) // Rotate over 1 second smoothly
            {
                elapsedTime += Time.deltaTime * (rotationSpeed / 90f);
                rotationCenter.Rotate(Vector3.forward, rotationSpeed * Time.deltaTime);
                yield return null;
            }

            Debug.Log("Rotation Complete");
            yield return new WaitForSeconds(5f); // Pause for 5 seconds
        }
    }
}