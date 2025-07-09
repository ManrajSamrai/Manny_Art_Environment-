// -----------------------------------------------------------------------------
// File: LightBeamTriggerScript
// Author: Scott Tinsley
// Contributors: Scott Tinsley
//
//
// Created: 01/07/2025
//
// Description: This gose along with the lightbeamreflection script and simply detects when this block is hit by that laser.
// 
// Unity Version: [6000.0.50f1 Hopefully this is the version you're on]
// Project: [Lost Realms]
// 
// Date last modified: [The date the last changes were made to this script, again in DD/MM/YY format]
//
//  01/07/2025
//  07/07/2025
//
// Last modified by: [If you're the last person to modify this script, put your name here and update the date above.]
//
// - Scott

using UnityEngine;

public class LightBeamTriggerScript : MonoBehaviour
{
    private bool isHitByLaser = false;
    public bool isgoalblock = false;
    public bool iscontinueblock = false;
    public bool ismirror = false;
    private bool beinghit = false;

    public void SetHitState(bool state)
    {
        isHitByLaser = state;

        if (state)
        {

        }

        if (isgoalblock && state)
        {
            Debug.Log("laser has hit goal block");
            beinghit = true;
        }
    }

    public bool IsHit()
    {
        return isHitByLaser;
    }
}
