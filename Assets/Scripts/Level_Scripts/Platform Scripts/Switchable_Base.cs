// -----------------------------------------------------------------------------
// File: [Switchable_Base]
// Author: [Jake Finney]
// Contributors: [Jake Finney]
// Created: [02/06/2025]
// Description: [Base class for any components that will be interactable via switches/levers.]
// 
// Unity Version: [6000.0.37f1]
// Project: [Lost Realms]
// 
// Date last modified: [02/06/2025]
// Last modified by: [Jake Finney]
//
// -----------------------------------------------------------------------------
using UnityEngine;

namespace LostRealms.Level {

    public abstract class Switchable_Base : MonoBehaviour {
        public uint _currentSwitchType { get; protected set; } = 0;
        public abstract void Switch(uint pathIndex);
    }
}
