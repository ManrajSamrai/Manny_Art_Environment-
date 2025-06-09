// -----------------------------------------------------------------------------
// File: [Moving_Platform]
// Author: [Jake Finney]
// Contributors: [Jake Finney]
// Created: [30/05/2025]
// Description: [Basic moving platform that moves between the provided points.]
// 
// Unity Version: [6000.0.37f1]
// Project: [Lost Realms]
// 
// Date last modified: [02/06/2025]
// Last modified by: [Jake Finney]
//
// -----------------------------------------------------------------------------
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace LostRealms.Level {
    [System.Serializable]
    public struct MovePath {
        [Tooltip("The switch id/number associated to this path.")] public uint RequiredSwitchID;
        public Transform[] MoveTargets;
    }
    public class Moving_Platform : Switchable_Base {
        private Transform[] _moveTargets;
        [SerializeField] private MovePath[] _movePaths;
        [SerializeField] private float _platformSpeed = 5f;
        [SerializeField, Tooltip("How many seconds the platform will stay stationary for when reaching their destination.")] private float _stationaryTime = 1f;
        private Dictionary<uint, Transform[]> _pathDict;
        private int _currentPointIndex = 0;
        private float _currentIdleTime = 0;
        private bool _reverseDirection = false;
        private bool _switchQueued = false;

        private void Start() {
            _pathDict = new Dictionary<uint, Transform[]>();
            foreach (MovePath path in _movePaths) {
                _pathDict.Add(path.RequiredSwitchID, path.MoveTargets);
            }
            _pathDict.TryGetValue(0, out _moveTargets);
        }

        public override void Switch(uint pathIndex) {
            if (_switchQueued) return;
            _switchQueued = true;
            _currentSwitchType = pathIndex;
            //Depending on if the current path is finished, switch path. Otherwise continue until it finishes.
            StartCoroutine(DoSwitchCheck());
        }

        private IEnumerator DoSwitchCheck() {
            while(_currentPointIndex != 0 || _currentIdleTime <= 0) {
                yield return null;
            }
            _currentPointIndex = 0;
            _pathDict.TryGetValue(_currentSwitchType, out _moveTargets);
            _switchQueued = false;
        }

        private void FixedUpdate() { // Using FixedUpdate so that it moves the platform in time with the physics engine to prevent awkward jitter for the player.
            if(Vector3.Distance(transform.position, _moveTargets[_currentPointIndex].position) <= 0f && _currentIdleTime <= 0) {
                _currentIdleTime = _stationaryTime;
                if (_reverseDirection) {
                    if(_currentPointIndex - 1 < 0) {
                        _reverseDirection = false;
                        _currentPointIndex++;
                    } else {
                        _currentPointIndex--;
                    }
                } else {
                    if (_currentPointIndex + 1 >= _moveTargets.Length) {
                        _currentPointIndex--;
                        _reverseDirection = true;
                    } else {
                        _currentPointIndex++;
                    }
                }
            }
            if(_currentIdleTime > 0) {
                _currentIdleTime -= Time.fixedDeltaTime;
                return;
            }
            transform.position = Vector3.MoveTowards(transform.position, _moveTargets[_currentPointIndex].position, _platformSpeed * Time.fixedDeltaTime);
        }

        private void OnTriggerEnter(Collider other) {
            if (!other.gameObject.CompareTag("Player")) return;
            if(other.transform.parent == transform) return;
            other.transform.SetParent(transform);
        }

        private void OnTriggerExit(Collider other) {
            if (!other.gameObject.CompareTag("Player")) return;
            if (other.transform.parent != transform) return;
            other.transform.SetParent(null);
        }
    }
}