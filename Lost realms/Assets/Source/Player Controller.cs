// -----------------------------------------------------------------------------
// File: Player Controller
// Author: Charlie Wargent
// Contributors: N/A
// Created: 3/6/2025
// Description: Used to control the player
//
// Unity Version: 6000.0.50f1
// Project: Lost Realms
//
// Date last modified: 9/6/2025
// Last modified by: Charlie Wargent
//
// -----------------------------------------------------------------------------

using System;
using UnityEngine;
using UnityEngine.UIElements;

public class PlayerController : MonoBehaviour
{

    private Rigidbody m_rigidbody;
    public float speed;

    private bool m_isOnTheGround;
    
    private void Start()
    {
        
        if (!TryGetComponent<Rigidbody>(out m_rigidbody))
        {
            throw new MissingComponentException("There is no rigidbody component under the game object");
        }
    }

   // public void

    private void FixedUpdate()
    {

        // TO DO/FIX: FIX THIS SHIT CODE. MAKE IT SO THE PLAYER DOES NOT KEEP SNAPPING INTO THE GROUND AND ALLOW SMOOTH MOVEMENT IN GENERAL

        Vector3 horizontalInput = new Vector2(Input.GetAxis("Horizontal"), 0);

        m_rigidbody.MovePosition(transform.position + (speed * Time.deltaTime * horizontalInput));

        Vector3 downRay = transform.TransformDirection(Vector3.down); // Creates a raycast to the floor to check if the player is on the ground

        if (Physics.Raycast(transform.position, downRay, 1f))
        {
            m_rigidbody.linearVelocity = downRay * 7; // Makes the player snap to the ground so they dont go flying
            m_isOnTheGround = true;
        }
        else
        {
            m_isOnTheGround = false;
            Debug.Log("player is flying in the air");
        }
    }
}