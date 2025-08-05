using UnityEngine;

// -----------------------------------------------------------------------------
// File: [PauseGameplaySounds]
// Author: [Alex Costin]
// Contributors: [Alex Costin]
// Created: [05/08/2025]
// Description: [Stores all Gameplay Sounds that need to be paused based on the "Pausable" tag]
// 
// Unity Version: [6000.0.50f1]
// Project: [Lost Realms]
// 
// Date last modified: [05/08/2025]
// Last modified by: [Alex Costin]
//
// -----------------------------------------------------------------------------
public class PauseGameplaySounds : MonoBehaviour
{

    [HideInInspector] public GameObject[] PausedEmitters;

    void Awake()
    {

        PausedEmitters = GameObject.FindGameObjectsWithTag("Pausable");
    }


}

