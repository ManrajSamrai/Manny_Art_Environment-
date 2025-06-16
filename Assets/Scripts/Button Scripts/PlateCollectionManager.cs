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
// Unity Version: [6000.0.37f1]
// Project: [Lost Realms]
// 
// Date last modified: [03/06/25]
// Last modified by: [Alex Costin]
//
// -----------------------------------------------------------------------------
public class PlateCollectionManager : MonoBehaviour
{
    [SerializeField] List<GameObject> _buttonList;
    [SerializeField] GameObject _sequenceDoor;
    [HideInInspector] public int ButtonsPressed;

    private void Update()
    {
        if (ButtonsPressed >= _buttonList.Count)
        {
            Destroy(_sequenceDoor);
        }
    }
}
