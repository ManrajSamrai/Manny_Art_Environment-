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
        /// <summary>
        /// Switch method to only provide a basic int value for logic. Used for things like switching platform pathing.
        /// </summary>
        /// <param name="pathIndex"></param>
        public virtual void Switch(uint pathIndex = 0) { }
        /// <summary>
        /// Switch method that provides an object reference to the caller, can cast it to the required type to gain info.
        /// </summary>
        /// <param name="switcher"></param>
        public virtual void Switch(object switcher, bool enabled = true) { }

        public virtual void Switch(object switcher, int pathIndex = 0, bool enabled = true) {
            Switch((uint)pathIndex);
            Switch(switcher, enabled);
        }
    }
}
