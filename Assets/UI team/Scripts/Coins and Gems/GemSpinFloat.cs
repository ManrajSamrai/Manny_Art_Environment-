// -----------------------------------------------------------------------------
// File: GemSpinFloat
// Author: Nawraa A     
// Contributors: N/A
// Created: 01/06/25
// Description: script makes the gem float and spin for a lil fancy effect
// 
// Unity Version: [6000.0.37f1 Hopefully this is the version you're on]
// Project: [Lost Realms]
// 
// Date last modified: N/A
// Last modified by: N/A
//
// -----------------------------------------------------------------------------
using System;
using UnityEngine;

public class GemSpinFloat : MonoBehaviour
{
    public float rotationSpeed = 50f;       // Degrees per second
    public float floatSpeed = 1f;           // Speed of the up-down motion
    [SerializeField, Range(0, 1f)] private float floatAmplitude =  0.5f;     // Height of floating

    private Vector3 initialPosition;

    void Start()
    {
        initialPosition = transform.position;
    }

    void Update()
    {
        // Rotate around Y-axis
        transform.Rotate(Vector3.up, rotationSpeed * Time.deltaTime);

        // Float up and down
        float newY = initialPosition.y + Mathf.Sin(Time.time * floatSpeed) * floatAmplitude;
        transform.position = new Vector3(transform.position.x, newY, transform.position.z);
    }
}
