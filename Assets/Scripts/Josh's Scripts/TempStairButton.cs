// -----------------------------------------------------------------------------
// File: TempStairButton
// Author: Joshua Byrne
// Contributors: [Everyone who's made modifications to this script]
//
// - Josh Byrne
//
// Created: 30/05/2025
//
// Description: Temporary button trigger that controls the stair trap system. 
// Pressing the button toggles the slide mechanism on connected stairs.
//
// Unity Version: [6000.0.50f1 Hopefully this is the version you're on]
// Project: [Lost Realms]
// 
// Date last modified: 30/06/2025
//
// Last modified by: Josh


using NUnit.Framework;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TempStairButton : MonoBehaviour
{
    public List<GameObject> Stairs;

    private StairController stairController;

    private Vector3 originalPosition;
    public float pressDepth = 0.1f; // How far the button goes down
    public float pressSpeed = 5f;

    private bool isPressed = false;

    private void Start()
    {
        originalPosition = transform.localPosition;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            isPressed = true;

            foreach (GameObject stair in Stairs)
            {
                stairController = stair.GetComponent<StairController>();
                stairController.slideSwitch = true;
            }

            if (stairController != null && stairController.stairsActivated)
            {
                foreach (GameObject stair in Stairs)
                {
                    stairController = stair.GetComponent<StairController>();
                    stairController.slideSwitch = false;
                    stairController.ReActivateStairs();
                }
            }
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            isPressed = false;
        }
    }

    private void Update()
    {
        Vector3 targetPosition = isPressed
            ? originalPosition - new Vector3(0, pressDepth, 0)
            : originalPosition;

        transform.localPosition = Vector3.Lerp(transform.localPosition, targetPosition, Time.deltaTime * pressSpeed);
    }
}
