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
// Date last modified: 3/6/2025
// Last modified by: Charlie Wargent
//
// -----------------------------------------------------------------------------
using UnityEngine;
using UnityEngine.InputSystem;
public class PlayerController : MonoBehaviour
{
    [SerializeField] private Camera m_Camera;
    private Rigidbody m_Rigidbody;
    private static float speed = 3.0f;
    void Start()
    {
        m_Rigidbody = GetComponent<Rigidbody>();
    }
    private void GetCameraPosition()
    {
    }
    void Update()
    {
    }
}