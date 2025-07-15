// -----------------------------------------------------------------------------
// File: [Water_Platform]
// Author: [Veronica]
// Contributors: [Veronica]
// Created: [15/07/25]
// Description: [Moves the platform the the waters Y axis ]
// 
// Unity Version: [6000.0.37f1]
// Project: [Lost Realms]
// 
// Date last modified: [15/07/25]
// Last modified by: [Veronica]
//
// -----------------------------------------------------------------------------
using TMPro;
using UnityEngine;

public class Water_Platform : MonoBehaviour
{
    [SerializeField] Water_Mechanic _water;
    private Rigidbody _waterPlatformRb;
    private bool _isOnPlatform;
    private bool _isOnWater;
    private Vector3 _offSet;
    private 

    void Start()
    {        
        //_water = GetComponent<Water_Mechanic>();
        //waterPlatformRb = GetComponent<Rigidbody>();
        
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.transform.parent != null && other.transform.parent.CompareTag("Player")) return;
        if (other.transform.parent == transform) return;
        other.transform.SetParent(transform);
        _isOnPlatform = true;
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.transform.parent != null && other.transform.parent.CompareTag("Player")) return;
        //if (!other.gameObject.CompareTag("Player")) return;
        if (other.transform.parent != transform) return;
        other.transform.SetParent(null);
        _isOnPlatform = false;

    }

    private void FixedUpdate() => DetectWater();

    private void DetectWater()
    {
        if(_water == null) { return; }
        //make the offset for the bottom of the platform when it detects the top
        //of the waters y position (trigger collider)and moves it according to the water movement.

        //offset platform rb so it gets the bottom Y instead of the middle Y
        float waterTop = _water.transform.position.y + _water.transform.localScale.y / 2;
        transform.position = new Vector3(transform.position.x, waterTop, transform.position.z);
    }
}
