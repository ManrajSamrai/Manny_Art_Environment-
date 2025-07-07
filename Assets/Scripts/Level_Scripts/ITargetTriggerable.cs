// -----------------------------------------------------------------------------
// File: [ITargetTriggerable]
// Author: [Jake Finney]
// Contributors: [Jake Finney]
// Created: [23/06/2025]
// Description: [Interface that will handle the logic calls for throwable items hitting this object.]
// 
// Unity Version: [6000.0.50f1]
// Project: [Lost Realms]
// 
// Date last modified: [23/06/2025]
// Last modified by: [Jake Finney]
//
// -----------------------------------------------------------------------------
using UnityEngine;

namespace LostRealms.Level {
    public interface ITargetTriggerable {

        public abstract void Trigger(object item);
    }
}