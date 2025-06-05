using UnityEngine;

// -----------------------------------------------------------------------------
// File: [SequenceButton]
// Author: [Alex Costin]
// Contributors: [Alex Costin]
// Created: [03/06/25]
// Description: [these buttons are a collection, where all of them need to be pressed to open the door]
// 
// Unity Version: [6000.0.37f1]
// Project: [Lost Realms]
// 
// Date last modified: [03/06/25]
// Last modified by: [Alex Costin]
//
// -----------------------------------------------------------------------------
public class SequenceButton : MonoBehaviour
{
    [SerializeField] SequenceManager _sequenceManager;
    Collider _collider;

    private void Awake()
    {
        _collider = GetComponent<Collider>();
    }
    private void OnTriggerEnter(Collider playercollderEnter)
    {
        if(playercollderEnter.tag == "Player")
        {
            _sequenceManager.ButtonsPressed++;
            _collider.enabled = false;
        }
    }
}
