// -----------------------------------------------------------------------------
// File: [Moving_Platform]
// Author: [Jake Finney]
// Contributors: [Jake Finney]
// Created: [30/05/2025]
// Description: [Basic moving platform that moves between the provided points.]
// 
// Unity Version: [6000.0.50f1]
// Project: [Lost Realms]
// 
// Date last modified: [06/06/2025]
// Last modified by: [Jake Finney]
//
// -----------------------------------------------------------------------------
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

namespace LostRealms.Level {
    public enum PlatformEasingStyle {
        Linear,
        Sine
    }
    [System.Serializable]
    public struct MovePath {
        [Tooltip("The switch id/number associated to this path.")] public uint RequiredSwitchID;
        public Transform[] MoveTargets;
    }
    public class Moving_Platform : Switchable_Base {
        private Transform[] _moveTargets;
        [SerializeField] private MovePath[] _movePaths;
        [SerializeField] private PlatformEasingStyle _easingStyle = PlatformEasingStyle.Linear;
        [SerializeField] private bool _matchTargetRotation = false;
        [SerializeField] private float _platformSpeed = 5f;
        [SerializeField] private float _platformRotationSpeed = 5f;
        [SerializeField, Tooltip("How many seconds the platform will stay stationary for when reaching their destination.")] private float _stationaryTime = 1f;
        private Dictionary<uint, Transform[]> _pathDict;
        private int _currentPointIndex = 0;
        private float _currentIdleTime = 0;
        private bool _reverseDirection = false;
        private bool _switchQueued = false;
        private float _originalTargetDistance = 0;

        private void Start() {
            _pathDict = new Dictionary<uint, Transform[]>();
            foreach (MovePath path in _movePaths) {
                _pathDict.Add(path.RequiredSwitchID, path.MoveTargets);
            }
            _pathDict.TryGetValue(0, out _moveTargets);
            _originalTargetDistance = Vector3.Distance(transform.position, _moveTargets[0].position);
        }

        public override void Switch(uint pathIndex) {
            if (_switchQueued) return;
            _switchQueued = true;
            _currentSwitchType = pathIndex;
            //Depending on if the current path is finished, switch path. Otherwise continue until it finishes.
            StartCoroutine(DoSwitchCheck());
        }

        private IEnumerator DoSwitchCheck() {
            while (_currentPointIndex != 0 || _currentIdleTime <= 0) {
                yield return null;
            }
            _currentPointIndex = 0;
            _originalTargetDistance = Vector3.Distance(transform.position, _moveTargets[0].position);
            _pathDict.TryGetValue(_currentSwitchType, out _moveTargets);
            _switchQueued = false;
        }

        private void FixedUpdate() { // Using FixedUpdate so that it moves the platform in time with the physics engine to prevent awkward jitter for the player.
            float distance = Vector3.Distance(transform.position, _moveTargets[_currentPointIndex].position);
            if (distance <= 0.05f && _currentIdleTime <= 0) {
                transform.position = _moveTargets[_currentPointIndex].position;
                if(_matchTargetRotation) transform.rotation = _moveTargets[_currentPointIndex].rotation;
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
                _originalTargetDistance = Vector3.Distance(transform.position, _moveTargets[_currentPointIndex].position);
            }
            if (_currentIdleTime > 0) {
                _currentIdleTime -= Time.fixedDeltaTime;
                return;
            }
            if (_matchTargetRotation) {
                transform.rotation = Quaternion.Slerp(transform.rotation, _moveTargets[_currentPointIndex].rotation, _platformRotationSpeed * Time.fixedDeltaTime);
            }
            if (_easingStyle == PlatformEasingStyle.Linear) {
                transform.position = Vector3.MoveTowards(transform.position, _moveTargets[_currentPointIndex].position, _platformSpeed * Time.fixedDeltaTime);
            }else { //Slow speed down depending on distance from target. Once they're around 75% of the way, slow down
                float perc = (distance / _originalTargetDistance) * 100;
                transform.position = Vector3.Lerp(transform.position, _moveTargets[_currentPointIndex].position, perc > 0.25f ? _platformSpeed * Time.fixedDeltaTime : (_platformSpeed * 0.3f) * Time.fixedDeltaTime);
            }
        }

        private void OnTriggerEnter(Collider other) {
            if (!other.gameObject.CompareTag("Player")) return;
            if (other.transform.parent == transform) return;
            other.transform.SetParent(transform);
        }

        private void OnTriggerExit(Collider other) {
            if (!other.gameObject.CompareTag("Player")) return;
            if (other.transform.parent != transform) return;
            other.transform.SetParent(null);
        }
    }
}