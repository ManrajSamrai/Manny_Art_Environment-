// -----------------------------------------------------------------------------
// File: [Flammable_Object_Base]
// Author: [Jake Finney]
// Contributors: [Jake Finney]
// Created: [04/06/2025]
// Description: [Base class that anything using the FlammableStates will inherit from.]
// 
// Unity Version: [6000.0.50f1]
// Project: [Lost Realms]
// 
// Date last modified: [23/06/2025]
// Last modified by: [Jake Finney]
//
// -----------------------------------------------------------------------------
using System;
using UnityEngine;

namespace LostRealms.Level {
    public enum FlammableType {
        Lit,
        Unlit,
        Burning,
        Doused
    }
    public abstract class Flammable_Object_Base : MonoBehaviour {
        [field: SerializeField] public FlammableType State { get; protected set; }
        public Action<FlammableType> OnStateUpdated;

        public abstract void UpdateState(FlammableType newState);
    }
}