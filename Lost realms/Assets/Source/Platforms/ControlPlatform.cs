// -----------------------------------------------------------------------------
// File: Control Platform
// Author: Charlie Wargent
// Contributors: N/A
// Created: 10/6/2025
// Description: You can control the platform to go up or down depending on where they want to go.
//
// Unity Version: 6000.0.50f1
// Project: Lost Realms
//
// Date last modified: 10/6/2025
// Last modified by: Charlie Wargent
//
// -----------------------------------------------------------------------------

using UnityEngine;

public class ControlPlatform : MonoBehaviour
{
    private float m_smooth = 5.0f;
    private float m_tiltAngle = 20.0f; 
    
    

    // Update is called once per frame
    void Update()
    {
        float tiltAroundZ = Input.GetAxis("Horizontal") * m_tiltAngle;
        float tiltAroundX = Input.GetAxis("Vertical") * m_tiltAngle;

        Quaternion target = Quaternion.Euler(tiltAroundX, 0, tiltAroundZ);

        transform.rotation = Quaternion.Slerp(transform.rotation, target, Time.deltaTime * m_smooth);
    }
}
