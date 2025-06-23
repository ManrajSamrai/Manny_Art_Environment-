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
// Date last modified: [18/06/25]
// Last modified by: [Alex Costin]
//
// -----------------------------------------------------------------------------
public class PlateCollectionManager : MonoBehaviour
{
    [Tooltip("the list of pressure plates that will be triggered to open the door")]
    [SerializeField] List<GameObject> _plateList;

    [Tooltip(" the that will be opened after all plates have been triggered")]
    [SerializeField] GameObject _sequenceDoor;

    [HideInInspector] public int ButtonsPressed;

    private void Update()
    {
        if (ButtonsPressed >= _plateList.Count)
        {
            Destroy(_sequenceDoor);
        }
    }
}
