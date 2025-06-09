using UnityEngine;

// -----------------------------------------------------------------------------
// File: [SequenceTrigger]
// Author: [Alex Costin]
// Contributors: [Alex Costin]
// Created: [03/06/25]
// Description: [these buttons are a collection, where all of them need to be pressed to open the door]
// 
// Unity Version: [6000.0.37f1]
// Project: [Lost Realms]
// 
// Date last modified: [07/06/25]
// Last modified by: [Alex Costin]
//
// -----------------------------------------------------------------------------
public class SequenceTrigger : MonoBehaviour
{
    SequenceManager sequenceManager;
    Collider buttonCollider;
    Material material;

    private void Awake()
    {
        material = GetComponent<Material>();
        buttonCollider = GetComponent<Collider>();
        sequenceManager = GameObject.Find("TriggerSequence").GetComponent<SequenceManager>();
    }
    private void OnTriggerEnter(Collider other)
    {
        if(other.tag == "Player")
        {
            sequenceManager.ButtonsPressed++;
            buttonCollider.enabled = false;

        }
    }
}
