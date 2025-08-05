// -----------------------------------------------------------------------------
// File: Camera Move
// Author: Charlie Wargent
// Contributors: N/A
// Created: 14/7/2025
// Description: Used to move the camera when UI elements are pressed
// 
// Unity Version: [6000.0.50f1 Hopefully this is the version you're on]
// Project: [Lost Realms]
// 
// Date last modified: 21/7/2025
// Last modified by: Charlie
//
// -----------------------------------------------------------------------------

using UnityEngine;
using Unity.Cinemachine;

public class CameraMoving : MonoBehaviour
{
    private Camera _camera;
    private float _speed = 5.0f;
    public Transform target;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _camera = GetComponent<Camera>();
        
        
    }



    // Update is called once per frame
    void Update()
    {
        
    }
}
