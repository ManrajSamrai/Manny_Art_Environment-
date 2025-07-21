using FMODUnity;
using UnityEngine;

// -----------------------------------------------------------------------------
// File: [CollectionPlate]
// Author: [Alex Costin]
// Contributors: [Alex Costin]
// Created: [03/06/25]
// Description: [these buttons are a collection, where all of them need to be pressed to open the door]
// 
// Unity Version: [6000.0.50f1]
// Project: [Lost Realms]
// 
// Date last modified: [18/07/25]
// Last modified by: [Alex Costin]
//
// -----------------------------------------------------------------------------
public class CollectionPlate : MonoBehaviour
{
    PlateCollectionManager _plateCollectionManager;
    Collider _plateCollider;
    [SerializeField] StudioEventEmitter _pressureSoundEmitter;

    private void Awake()
    {

        _plateCollider = GetComponent<Collider>();
        _plateCollectionManager = GameObject.Find("PlateCollection").GetComponent<PlateCollectionManager>();
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.tag == "Player")
        {
            PlatePressed();
            _plateCollider.enabled = false;

        }
    }

    // makes sure that the sfx cannot play when alreay pressed
    public void PlatePressed() 
    {
        if (_plateCollider.enabled)
        {
            PlayPlateSound();
            _plateCollectionManager.AmountPressed++;
        }
    }

    // null check for when the 
    void PlayPlateSound() 
    {
        if(_pressureSoundEmitter != null) 
        {
            _pressureSoundEmitter.Play();
        }
    }
}
