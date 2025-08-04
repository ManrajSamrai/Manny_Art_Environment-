using FMODUnity;
using UnityEngine;

// -----------------------------------------------------------------------------
// File: [BackgroundMusic]
// Author: [Alex Costin]
// Contributors: [Alex Costin]
// Created: [15/06/2025]
// Description: [plays background music]
// 
// Unity Version: [6000.0.50f1]
// Project: [Lost Realms]
// 
// Date last modified: [15/07/2025]
// Last modified by: [Alex Costin]
//
// -----------------------------------------------------------------------------

public class BackgroundMusic : MonoBehaviour
{
    StudioEventEmitter _levelMusicEmitter;

    void Awake()
    {
        _levelMusicEmitter = GetComponent<StudioEventEmitter>();
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //TO DO: have multiple music tracks based on the level
        PlayLevelMusic();
    }

   // null check for level music
   void PlayLevelMusic() 
    {
        if(_levelMusicEmitter == null) {return;}
        _levelMusicEmitter.Play();
    }


}
