using NUnit.Framework;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TempStairButton : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    public List<GameObject> Stairs;

    private StairController stairController; // Reference to the StairController script to check if the trap can close
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            foreach (GameObject stair in Stairs)
            {
                
                stairController = stair.GetComponent<StairController>(); // Get the StairController component attached to the same GameObject
                stairController.slideSwitch = true; // Enable the slide switch to allow the stairs to be activated

            }
        }
        
        if (other.CompareTag("Player") && stairController.stairsActivated)
        {
            foreach (GameObject stair in Stairs)
            {
                stairController = stair.GetComponent<StairController>(); // Get the StairController component attached to the same GameObject
                stairController.slideSwitch = false; // Disable the slide switch to prevent further activation
                stairController.ReActivateStairs(); // Call the ActivateStairs method to close the stairs
            }
        }
    }
}

