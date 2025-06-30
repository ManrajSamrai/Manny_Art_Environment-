// -----------------------------------------------------------------------------
// File: StopPlayer
// Author: Joshua Byrne
// Contributors: [Everyone who's made modifications to this script]
//
// - Josh Byrne
//
// Created: 30/05/2025
//
// Description: Controls temporary gravity modification when player interacts
// with sliding stairs. Used to increase or reset gravity dynamically.
//
// Unity Version: [6000.0.50f1 Hopefully this is the version you're on]
// Project: [Lost Realms]
// 
// Date last modified: 30/06/2025
//
// Last modified by: Josh


using System.Collections;
using Unity.VisualScripting;
using UnityEngine;

public class StopPlayer : MonoBehaviour
{
    
    public float SlideEffect = 50f; // Adjust the slide effect value as needed


    private Rigidbody_Player_Controller playerController;

    private float previousGravity;



    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            previousGravity = GameObject.FindGameObjectWithTag("Player").GetComponent<Rigidbody_Player_Controller>().Gravity;
            IncreaseGravity();
        }
    }

    private void OnCollisionExit(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            ResetGravity();
        }
    }


    public void IncreaseGravity()
    {
        Rigidbody_Player_Controller playerController = GameObject.FindGameObjectWithTag("Player").GetComponent<Rigidbody_Player_Controller>();

        playerController.Gravity = SlideEffect;
    }

    public void ResetGravity()
    {
        Rigidbody_Player_Controller playerController = GameObject.FindGameObjectWithTag("Player").GetComponent<Rigidbody_Player_Controller>();

        playerController.Gravity = previousGravity;
    }

    public void BaseGravitySet()
    {
        Rigidbody_Player_Controller playerController = GameObject.FindGameObjectWithTag("Player").GetComponent<Rigidbody_Player_Controller>();

        playerController.Gravity = 50f;
    }


}
