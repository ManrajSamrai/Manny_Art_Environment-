// -----------------------------------------------------------------------------
// File: Camera Controller
// Author: Charlie Wargent
// Contributors: N/A
// Created: 4/6/2025
// Description: Used to control the camera 
//
// Unity Version: 6000.0.50f1
// Project: Lost Realms
//
// Date last modified: 4/6/2025
// Last modified by: Charlie Wargent
//
// -----------------------------------------------------------------------------


using UnityEngine;

public class CameraController : MonoBehaviour
{
    public Transform m_player;
    private Vector3 m_offset = new(0, 0 , -20);

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        transform.position = m_player.position + m_offset;

    }
}
