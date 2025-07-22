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
//  18/07/2025
//  22/07/2025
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

    void Start()
    {
        lineRenderer = GetComponent<LineRenderer>(); //Force component to variable
        lightbeamreflection = GetComponent<LightBeamReflection>(); //Force component to variable
        triggerScript = GetComponent<LightBeamTriggerScript>(); //Force component to variable

        if (lineRenderer != null)
        {
            lineRenderer.enabled = false; //Turn everything off
        }
        if (lightbeamreflection != null)
        {
            lightbeamreflection.enabled = false; //Turn eveything off
        }
    }

    void Update()
    {
        if (triggerScript == null) //If the gameobject the script is on dosent also have trigger script then dont do anything
        {
            Debug.Log("No trigger script");
            return;
        }

        bool isHit = triggerScript.IsHit();

        //Debug.Log("Laser is" +  isHit);

        if (lineRenderer != null)
        {
            lineRenderer.enabled = isHit; //Turn the linereder component on if its hit
        }

        if (lightbeamreflection != null)
        {
            lightbeamreflection.enabled = isHit; //Turn the lightveam reflection script on if its hit
        }
    }
}
