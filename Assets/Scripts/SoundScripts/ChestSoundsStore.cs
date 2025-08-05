// -----------------------------------------------------------------------------
// File: [ChestSoundsStore]
// Author: [Alex Costin]
// Contributors: [Alex Costin]
// Created: [23/07/2025]
// Description: [stores null checks for the treasure Chest sfx]
// 
// Unity Version: [6000.0.50f1]
// Project: [Lost Realms]
// 
// Date last modified: [04/08/2025]
// Last modified by: [Alex Costin]
//
// -----------------------------------------------------------------------------
using FMODUnity;
using UnityEngine;

public class ChestSoundsStore : MonoBehaviour
{

   StudioEventEmitter
        _coinCollectSound,
        _hatCollectSound,
        _openSound,
        _shakeSound;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        _shakeSound = GameObject.Find("ShakeCollectSound").GetComponent<StudioEventEmitter>();
        _hatCollectSound = GameObject.Find("HatCollectSound").GetComponent<StudioEventEmitter>();
        _coinCollectSound = GameObject.Find("CoinCollectSound").GetComponent<StudioEventEmitter>();

        _openSound = GameObject.Find("Chest_Lid").GetComponent<StudioEventEmitter>();

    }

    // reference in "Chest_Script" to play sound (4 functions below)
    public void PlayShakeSound(bool isShaking) 
    {

        if (_shakeSound == null) { return; }

        if (isShaking == true)
        {
            _shakeSound.Play();
            return;
        }
        _shakeSound.Stop();


    }

    public void PlayOpenSound()
    {
        if (_openSound == null) { return; }
        _openSound.Play();

    }

    public void PlayCoinSound()
    {
        if (_coinCollectSound == null) { return; }
        _coinCollectSound.Play();

    }

    public void PlayHatSound()
    {
        if (_hatCollectSound == null) { return; }
        _hatCollectSound.Play();

    }
}
