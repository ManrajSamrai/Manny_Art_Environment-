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
<<<<<<< HEAD:Assets/Scripts/Button Scripts/PlateCollectionManager.cs
// Date last modified: [01/07/25]
// Last modified by: [Alex Costin]
=======
// Date last modified: [26/07/25] 
// Last modified by: [Alex Costin] 
>>>>>>> Production:Assets/Scripts/ButtonScripts/PlateCollectionManager.cs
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
<<<<<<< HEAD:Assets/Scripts/Button Scripts/PlateCollectionManager.cs
            _collectionDoorEmitter.Play();
=======
            PlayOpenSound(); 
>>>>>>> Production:Assets/Scripts/ButtonScripts/PlateCollectionManager.cs
            _sequenceDoor.SetActive(false);
            AmountPressed = 0;
        }

    }

<<<<<<< HEAD:Assets/Scripts/Button Scripts/PlateCollectionManager.cs
=======
    
    // null check for open collection door 
    private void PlayOpenSound() 
    {
        if (_collectionDoorEmitter == null){ return; }
        _collectionDoorEmitter.Play();

    }

>>>>>>> Production:Assets/Scripts/ButtonScripts/PlateCollectionManager.cs



}
