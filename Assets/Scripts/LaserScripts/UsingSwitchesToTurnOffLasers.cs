// -----------------------------------------------------------------------------
// File: UsingSwitchesToTurnOffLasers
// Author: Scott Tinsley
// Contributors: Scott Tinsley
//
//
// Created: 10/07/2025
//
// Description: This is my script to make the line render and the actual script turn on and off using jakes levers or any compatible activation method.
// 
// Unity Version: [6000.0.50f1 Hopefully this is the version you're on]
// Project: [Lost Realms]
// 
// Date last modified: [The date the last changes were made to this script, again in DD/MM/YY format]
//
//  10/07/2025
//  18/07/2025
//
// Last modified by: [If you're the last person to modify this script, put your name here and update the date above.]
//
// - Scott

using LostRealms.Level;
using UnityEngine;

public class UsingSwitchesToTurnOffLasers : Switchable_Base
{
    [SerializeField] private LightBeamReflection laserScript; //Gets the main laser beam script
    [SerializeField] private LineRenderer lineRenderer; //Gets the line render

    [SerializeField] private bool isLaserActive; //Variable to know if the laser is on or off

    private void Awake() //When the script starts
    {
        if (laserScript == null)
            laserScript = GetComponent<LightBeamReflection>(); //Forces the game object to the variable

        if (lineRenderer == null)
            lineRenderer = GetComponent<LineRenderer>(); //Forces the game object to the variable

        lineRenderer.enabled = isLaserActive;
        isLaserActive = true;

        if (laserScript != null)
            laserScript.SetLaserActive(isLaserActive);

    }


    public void SetlaserOnAndOff()
    {
        isLaserActive = !isLaserActive;

        if (laserScript != null)
        {
            laserScript.enabled = isLaserActive; 
            laserScript.SetLaserActive(isLaserActive);
        }

        if (lineRenderer != null)
        {
            lineRenderer.enabled = isLaserActive;
        }
    }


    public override void Switch(uint pathIndex = 0) //Usings jakes lever system to move the laser.
    {
        SetlaserOnAndOff();
        laserScript.SetLaserActive(isLaserActive);

    }

}
