// -----------------------------------------------------------------------------
// File: [MenuSounds]
// Author: [Alex Costin]
// Contributors: [Alex Costin]
// Created: [01/08/2025]
// Description: [contains a function that allows Menu Sounds to be played based on the button type]
// 
// Unity Version: [6000.0.50f1]
// Project: [Lost Realms]
// 
// Date last modified: [01/08/2025] 
// Last modified by: [Alex Costin] 
//
// -----------------------------------------------------------------------------
using FMODUnity;
using UnityEngine;

public class MenuSounds : MonoBehaviour
{
    string[] _soundType = {"Accept","Back","Hovering","Level_Select", "Paused" };


   StudioEventEmitter _soundsUI;
    private void Awake()
    {
        
        _soundsUI = GetComponent<StudioEventEmitter>();
    }

    public void PlayMenuSound(int soundIndex) // each sfx string has an index between 0-4
    {
        if (_soundsUI == null) { return; }

        _soundsUI.Play();
        _soundsUI.EventInstance.setParameterByNameWithLabel("UI_Actions", _soundType[soundIndex]);
    }
}
