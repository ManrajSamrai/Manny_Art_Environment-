// -----------------------------------------------------------------------------
// File: [Cold_Counter]
// Author: [Jake Finney]
// Contributors: [Jake Finney]
// Created: [02/06/2025]
// Description: [Component controlling the temperature/cold mechanic for the ice biome.]
// 
// Unity Version: [6000.0.37f1]
// Project: [Lost Realms]
// 
// Date last modified: [02/06/2025]
// Last modified by: [Jake Finney]
//
// -----------------------------------------------------------------------------
using System.Collections;
using UnityEngine;

namespace LostRealms.Level.Hazards {
    public class Cold_Counter : MonoBehaviour {
        [SerializeField] private GameObject _coldMeter;
        [SerializeField] private UnityEngine.UI.Image _coldImage;
        [SerializeField] private uint _buildUpInterval;
        private uint _increaseAmount = 1;
        private uint _currentCold = 0;
        private bool _enableBuildUp = false;

        public void BeginCold() {
            _enableBuildUp = true;
            StartCoroutine(HandleColdBuildup());
        }

        public void EndCold() {
            _enableBuildUp = false;
        }


        private IEnumerator HandleColdBuildup() {
            while (_enableBuildUp) {
                yield return new WaitForSeconds(_buildUpInterval);
            }
        }
    }
}