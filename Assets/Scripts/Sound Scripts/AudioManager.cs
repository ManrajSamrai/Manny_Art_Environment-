//using FMOD.Studio;
//using FMODUnity;
using UnityEngine;
// -----------------------------------------------------------------------------
// File: [AudioManager]
// Author: [Alex Costin]
// Contributors: [Alex Costin]
// Created: [23/06/25]
// Description: [this is where sounds are stored and can be referenced in by other scripts
// (it is also a singleton so there is only one instance across the whole game) ]
// 
// Unity Version: [6000.0.50f1]
// Project: [Lost Realms]
// 
// Date last modified: [24/06/25]
// Last modified by: [Alex Costin]
//
// -----------------------------------------------------------------------------
public class AudioManager : MonoBehaviour
{
    //StudioEventEmitter backgroundMusic;

    //public StudioEventEmitter
        //WalkingSound,
        //IdleSound,
        //PressureSound,
        //LeverSound,
        //CollectionDoorSound,
        //SlidingDoorSound,
        //DoorSnapSound;



    public static AudioManager AudioInstance;
    void Awake() 
    {
        AudioInstance = this;
        DontDestroyOnLoad(AudioInstance);
    }

    void Start()
    {
        //backgroundMusic = GameObject.Find("BackgroundEmitter").GetComponent<StudioEventEmitter>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

}
