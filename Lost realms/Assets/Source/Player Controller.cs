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
// Date last modified: 5/6/2025
// Last modified by: Charlie Wargent
//
// -----------------------------------------------------------------------------

using System;
using UnityEngine;
using UnityEngine.UIElements;

public class PlayerController : MonoBehaviour
{
   // [SerializeField] private Camera m_camera;

    private Rigidbody m_rigidbody;
    public float speed;

    private bool m_isOnTheGround;
    
    private void Start()
    {
        m_rigidbody = GetComponent<Rigidbody>();
       // m_rigidbody.linearDamping = 20;

        if (m_rigidbody == null)
        {
            throw new MissingReferenceException("The Rigidbody reference is not set in the inspector under the script.");
        }
    }

   // public void

    private void FixedUpdate()
    {

        Vector3 horizontalInput = new Vector2(Input.GetAxis("Horizontal"), 0);

        m_rigidbody.MovePosition(transform.position + (speed * Time.deltaTime * horizontalInput));

        Vector3 downRay = transform.TransformDirection(Vector3.down); // Creates a raycast to the floor to check if the player is on the ground

        if (Physics.Raycast(transform.position, downRay, 1f))
        {
            m_rigidbody.linearVelocity = downRay * 8;
            m_isOnTheGround = true;
        }
        else
        {
            m_isOnTheGround = false;
            Debug.Log("player is flying in the air");
        }
    }
}