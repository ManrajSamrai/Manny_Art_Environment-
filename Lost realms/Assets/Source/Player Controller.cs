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
// Date last modified: 4/6/2025
// Last modified by: Charlie Wargent
//
// -----------------------------------------------------------------------------

using System;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
   // [SerializeField] private Camera m_camera;

    private Rigidbody m_rigidbody;
    public float speed;

    private void Start()
    {
        m_rigidbody = GetComponent<Rigidbody>();

        if (m_rigidbody == null)
        {
            throw new MissingReferenceException("The Rigidbody reference is not set in the inspector under the script.");
        }
    }

    private void FixedUpdate()
    {
        Vector3 horizontalInput = new Vector2(Input.GetAxis("Horizontal"), 0);

        m_rigidbody.MovePosition(transform.position + (speed * Time.deltaTime * horizontalInput));

    }
}