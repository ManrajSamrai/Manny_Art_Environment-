// -----------------------------------------------------------------------------
// File: [Torch]
// Author: [Jake Finney]
// Contributors: [Jake Finney]
// Created: [29/07/2025]
// Description: [Class that force destroys a visual effect object once the effect after a set duraton.]
// 
// Unity Version: [6000.0.50f1]
// Project: [Lost Realms]
// 
// Date last modified: [29/07/2025]
// Last modified by: [Jake Finney]
//
// -----------------------------------------------------------------------------
using UnityEngine;

namespace LostRealms.VFX
{
    public class Destroy_VFX : MonoBehaviour
    {
        [SerializeField, Range(0, 10f)] private float _duration = 1f;

        private void Start() => Destroy(gameObject, _duration + 0.1f);
    }
}