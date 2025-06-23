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
// Date last modified: [07/06/25]
// Last modified by: [Alex Costin]
//
// -----------------------------------------------------------------------------
public class CollectionPlate : MonoBehaviour
{
    PlateCollectionManager plateCollectionManager;
    Collider buttonCollider;


    private void Awake()
    {

        buttonCollider = GetComponent<Collider>();
        plateCollectionManager = GameObject.Find("PlateCollection").GetComponent<PlateCollectionManager>();
    }
    private void OnTriggerEnter(Collider other)
    {
        if(other.tag == "Player")
        {
            plateCollectionManager.ButtonsPressed++;
            buttonCollider.enabled = false;

        }
    }
}
