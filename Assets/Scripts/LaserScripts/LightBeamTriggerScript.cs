// -----------------------------------------------------------------------------
// File: LightBeamTriggerScript
// Author: Scott Tinsley
// Contributors: Scott Tinsley, Alex Costin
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
//  08/07/2025
//  18/07/2025
//  22/07/2025
//  05/08/2025
//
// Last modified by: [If you're the last person to modify this script, put your name here and update the date above.]
//
// - Scott
// - Jake Finney
// - Scott
// - Alex Costin
//
// Contribution: [Alex Costin did sfx] 

using FMODUnity;
using LostRealms.Level;
using UnityEngine;

public class LightBeamTriggerScript : MonoBehaviour
{
    public bool isHitByLaser = false;
    public bool ishitgoalblock = false; //What variant of block is it
    public bool iscontinueblock = false; //What variant of block is it
    public bool ismirror = false; //What variant of block is it

   // [SerializeField] StudioEventEmitter _beamSound;

    [SerializeField, Tooltip("Any target switches you want to trigger when the goal block is hit by a laser. Works the same as the levers/switches/pressure plates.")] private Interactable_Switch_Targets[] _activationTargets;
    public void SetHitState(bool state)
    {
        isHitByLaser = state;

        //Debug.Log("Laser hit" + gameObject.name);

        if (ishitgoalblock)
        {

            TriggerSwitches(); //Triggers the switches function when ishitgoalblock is true
        }

        if (state)
        {

        }


    }

    private void TriggerSwitches() //Loops through the activationtargets and tells them laser has hit his block
    {
        for (int x = 0; x < _activationTargets.Length; x++) {
            for (int y = 0; y < _activationTargets[x].SwitchTargets.Length; y++) {
                _activationTargets[x].SwitchTargets[y].Switch(this, _activationTargets[x].ValueToPass, isHitByLaser);
            }
        }
    }

    public bool IsHit()
    {

        return isHitByLaser; //Variable that can be called to see if a block has been hit by a laser
    }

    // TO DO: get sounds working outside of Update function
    /*
    public void PlayBeamSound(string parameterName, bool reachedGoal )
    {
        if (_beamSound == null) { return; }
        if (reachedGoal == true)
        {
            _beamSound.Play();
            _beamSound.EventInstance.setParameterByNameWithLabel("Beam", parameterName);
            return;

        }
        _beamSound.Stop();
    }
    */
}
