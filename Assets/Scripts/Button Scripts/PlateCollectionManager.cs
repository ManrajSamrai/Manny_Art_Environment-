using FMODUnity;
using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;
// -----------------------------------------------------------------------------
// File: [PlateCollectionManager]
// Author: [Alex Costin]
// Contributors: [Alex Costin]
// Created: [03/06/25]
// Description: [this script causes a barrier to be destroyed after all buttons are pressed of the same colour]
// 
// Unity Version: [6000.0.50f1]
// Project: [Lost Realms]
// 
// Date last modified: [18/07/25]
// Last modified by: [Alex Costin]
//
// -----------------------------------------------------------------------------
public class PlateCollectionManager : MonoBehaviour
{

    // Plate functionality
    [SerializeField] List<GameObject> _plateList;
    [SerializeField] GameObject _sequenceDoor;
    [HideInInspector] public int AmountPressed;

    // sfx
    StudioEventEmitter _collectionDoorEmitter;
    [HideInInspector] public bool IsJinglePlaying = false;



    private void Awake()
    {
        _collectionDoorEmitter = GetComponent<StudioEventEmitter>();
    }
    private void Update()
    {
        if(AmountPressed >= _plateList.Count) 
        {
            PlayOpenSound();
            _sequenceDoor.SetActive(false);
            AmountPressed = 0;
        }

    }

    // null check for open collection door 
    private void PlayOpenSound() 
    {
        if (_collectionDoorEmitter != null)
        {

            _collectionDoorEmitter.Play();
        }
    
    }




}
