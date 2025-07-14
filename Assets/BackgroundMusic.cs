using UnityEngine;
using FMODUnity;
using Unity.VisualScripting;

// -----------------------------------------------------------------------------
// File: [BackgroundMusic]
// Author: [Alex Costin]
// Contributors: [Alex Costin]
// Created: [09/07/25]
// Description: [Plays the Background music in levels]
// 
// Unity Version: [6000.0.50f1]
// Project: [Lost Realms]
// 
// Date last modified: [09/07/23]
// Last modified by: [Alex Costin]
//
// -----------------------------------------------------------------------------
public class BackgroundMusic : MonoBehaviour
{

    StudioEventEmitter _backgroundEmitter;

    private void Awake()
    {
        _backgroundEmitter = GetComponent<StudioEventEmitter>();
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        PlayBackgroundMusic();
    }



   void PlayBackgroundMusic() 
   {
        if (_backgroundEmitter != null) 
        {
            _backgroundEmitter.Play();
        
        }
    
    
   }
}
