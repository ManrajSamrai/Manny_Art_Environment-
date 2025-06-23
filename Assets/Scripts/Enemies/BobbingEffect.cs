// -----------------------------------------------------------------------------
// File: BobbingEffect
// Author: Joshua Byrne
// Contributors: [Everyone who's made modifications to this script]
//
// - Josh Byrne
//
//
// Created: 11/06/2025
//
// Description: This causes the flying enemies to moves up and down adding more realism to the floating. 
// 
// Unity Version: [6000.0.50f1 Hopefully this is the version you're on]
// Project: [Lost Realms]
// 
// Date last modified: [The date the last changes were made to this script, again in DD/MM/YY format]
//  11/06/2025 
// 
//
//
// Last modified by: [If you're the last person to modify this script, put your name here and update the date above.]
//
// - Josh

using UnityEngine;

public class BobbingEffect : MonoBehaviour
{
    public float bobbingAmp = 0.5f;
    public float bobbingFreq = 1f;

    private Vector3 startLocalPos;

    void Start()
    {
        // Store the initial *local* position of the object
        startLocalPos = transform.localPosition;
    }

    void Update()
    {
        float bobOffset = Mathf.Sin(Time.time * bobbingFreq) * bobbingAmp;

        // Apply bobbing relative to the original local Y position
        transform.localPosition = new Vector3(
            startLocalPos.x,
            startLocalPos.y + bobOffset,
            startLocalPos.z);
    }
}
