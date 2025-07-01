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
// Date last modified: [25/06/25]
// Last modified by: [Alex Costin]
//
// -----------------------------------------------------------------------------
public class PlateCollectionManager : MonoBehaviour
{
    [SerializeField] List<GameObject> _plateList;
    [SerializeField] GameObject _sequenceDoor;
    [HideInInspector] public int AmountPressed;
    AudioManager audioManager;
    [HideInInspector] public bool IsJinglePlaying = false;


    private void Awake()
    {
        audioManager = GameObject.Find("AudioManager").GetComponent<AudioManager>();
    }
    private void Update()
    {
        if(AmountPressed >= _plateList.Count) 
        {
            audioManager.CollectionDoorSound.Play();
            Destroy(_sequenceDoor);
            AmountPressed = 0;
        }

    }




}
