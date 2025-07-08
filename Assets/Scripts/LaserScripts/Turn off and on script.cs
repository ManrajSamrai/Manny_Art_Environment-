// -----------------------------------------------------------------------------
// File: Turn off and on script
// Author: Scott Tinsley
// Contributors: Scott Tinsley
//
//
// Created: 07/07/2025
//
// Description: This script turns the lasers on and off when they meet certain requiments mostly when they are hit it turns lasers on and off. 
// 
// Unity Version: [6000.0.50f1 Hopefully this is the version you're on]
// Project: [Lost Realms]
// 
// Date last modified: [The date the last changes were made to this script, again in DD/MM/YY format]
//
//  07/07/2025
//
// Last modified by: [If you're the last person to modify this script, put your name here and update the date above.]
//
// - Scott

using UnityEngine;

public class Turnoffandonscript : MonoBehaviour
{
    private LineRenderer lineRenderer;
    private LightBeamReflection lightbeamreflection;
    private LightBeamTriggerScript triggerScript;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        lineRenderer = GetComponent<LineRenderer>();
        lightbeamreflection = GetComponent<LightBeamReflection>();
        triggerScript = GetComponent<LightBeamTriggerScript>();

        if (lineRenderer != null) lineRenderer.enabled = false;
        if (lightbeamreflection != null) lightbeamreflection.enabled = false;
    }

    // Update is called once per frame
    void Update()
    {
        if (triggerScript == null) return;

        bool isHit = triggerScript.IsHit(); //I

        if (lineRenderer != null) lineRenderer.enabled = isHit;

        if (lightbeamreflection != null) lightbeamreflection.enabled = isHit;
    }
}
