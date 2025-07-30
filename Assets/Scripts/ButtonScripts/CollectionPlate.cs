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
<<<<<<< HEAD:Assets/Scripts/Button Scripts/CollectionPlate.cs
// Date last modified: [01/07/25]
// Last modified by: [Alex Costin]
=======
// Date last modified: [26/07/25] 
// Last modified by: [Alex Costin] 
>>>>>>> Production:Assets/Scripts/ButtonScripts/CollectionPlate.cs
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
<<<<<<< HEAD:Assets/Scripts/Button Scripts/CollectionPlate.cs
    public void PlatePressed() 
=======

    // makes sure that the sfx cannot play when alreay pressed
    public void PlatePressed()
>>>>>>> Production:Assets/Scripts/ButtonScripts/CollectionPlate.cs
    {
        if (_plateCollider.enabled)
        {
            _pressureSoundEmitter.Play();
            _plateCollectionManager.AmountPressed++;
        }
    }
<<<<<<< HEAD:Assets/Scripts/Button Scripts/CollectionPlate.cs
=======


    // null check for when the 
    void PlayPlateSound()
    {
        if (_pressureSoundEmitter == null) { return; }
        _pressureSoundEmitter.Play();

    }
>>>>>>> Production:Assets/Scripts/ButtonScripts/CollectionPlate.cs
}
