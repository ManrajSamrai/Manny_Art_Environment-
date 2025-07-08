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
// Date last modified: [08/07/25]
// Last modified by: [Alex Costin]
//
// -----------------------------------------------------------------------------
public class PlateCollectionManager : MonoBehaviour
{
    [SerializeField] List<GameObject> _plateList;
    [SerializeField] GameObject _sequenceDoor;
    StudioEventEmitter _collectionDoorEmitter;
    [HideInInspector] public int AmountPressed;

    [HideInInspector] public bool IsJinglePlaying = false;



    private void Awake()
    {
        _collectionDoorEmitter = GetComponent<StudioEventEmitter>();
    }
    private void Update()
    {
        if(AmountPressed >= _plateList.Count) 
        {
            PlayCollectionDoorSound();
            _sequenceDoor.SetActive(false);
            AmountPressed = 0;
        }

    }
    void PlayCollectionDoorSound() 
    {
        if (_collectionDoorEmitter != null) 
        {
            _collectionDoorEmitter.Play();
        }
    
    }




}
