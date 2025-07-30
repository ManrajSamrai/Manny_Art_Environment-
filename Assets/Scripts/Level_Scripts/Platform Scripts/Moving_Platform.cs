

// -----------------------------------------------------------------------------
// File: [Moving_Platform]
// Author: [Jake Finney]
// Contributors: [Jake Finney, Alex Costin] 
// Created: [30/05/2025]
// Description: [Basic moving platform that moves between the provided points.]
// 
// Unity Version: [6000.0.50f1]
// Project: [Lost Realms]
// 
<<<<<<< HEAD
// Date last modified: [08/07/2025]
// Last modified by: [Jake Finney]
=======
// Date last modified: [25/07/2025] 
// Last modified by: [Alex Costin] 
// Contribution: [Alex Costin did sfx] 
>>>>>>> Production
//
// -----------------------------------------------------------------------------
using FMODUnity;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace LostRealms.Level
{
    public enum PlatformEasingStyle
    {
        Linear,
        Sine
    }
    [System.Serializable]
    public struct MovePath
    {
        [Tooltip("The switch id/number associated to this path.")] public uint RequiredSwitchID;
        public Transform[] MoveTargets;
        [Tooltip("The amount of power core stations to be triggered for this switch path to be enabled.")] public int RequiredStations;
    }
    public class Moving_Platform : Switchable_Base
    {
        private Transform[] _moveTargets;
        [SerializeField, Tooltip("The list of possible paths that you want this platform to move in. The first entry will be the default.")] private MovePath[] _movePaths;
        [SerializeField, Tooltip("Controls the style the platform will move in.\nLinear = Moves the same speed the entire time.\nSine = Moves slower as it approaches the end target.")] private PlatformEasingStyle _easingStyle = PlatformEasingStyle.Linear;
        [SerializeField] private bool _matchTargetRotation = false;
        [SerializeField, Range(0, 30f)] private float _platformSpeed = 5f;
        [SerializeField, Range(0, 30f)] private float _platformRotationSpeed = 5f;
        [SerializeField, Tooltip("How many seconds the platform will stay stationary for when reaching their destination."), Range(0f, 5f)] private float _stationaryTime = 1f;
        [SerializeField, Tooltip("Whether or not the platform will teleport Koa on top of it when it detects Koa underneath while moving.")] private bool _performSquishChecks = true;
        private Dictionary<uint, Transform[]> _pathDict;
        private Dictionary<uint, MovePath> _movePathDict;
        private int _currentPointIndex = 0;
        private float _currentIdleTime = 0;
        private bool _reverseDirection = false;
        private bool _switchQueued = false;
        private float _originalTargetDistance = 0;
        private int _currentStations = 0;
        private uint _previousSwitchType = 0;
        private List<Transform> _lateUpdatCollection;
        private List<Transform> _lateUpdateRemoval;
        private Vector3 _previousPosition;

<<<<<<< HEAD
=======

        // sfx 
>>>>>>> Production
        bool _isOnPlatform;
        StudioEventEmitter _movingSound;

        private void Start()
        {
            _movingSound = GetComponent<StudioEventEmitter>();
            _pathDict = new Dictionary<uint, Transform[]>();
            _movePathDict = new Dictionary<uint, MovePath>();
            _lateUpdatCollection = new List<Transform>();
            _lateUpdateRemoval = new List<Transform>();
            foreach (MovePath path in _movePaths)
            {
                _pathDict.Add(path.RequiredSwitchID, path.MoveTargets);
                _movePathDict.Add(path.RequiredSwitchID, path);
            }
            _pathDict.TryGetValue(0, out _moveTargets);
            _originalTargetDistance = Vector3.Distance(transform.position, _moveTargets[0].position);
            _previousPosition = transform.position;
        }

        public override void Switch(uint pathIndex)
        {
            if (_switchQueued) return;
            _switchQueued = true;
            _currentSwitchType = pathIndex;
            //Depending on if the current path is finished, switch path. Otherwise continue until it finishes.
            StartCoroutine(DoSwitchCheck());
        }

        public override void Switch(object switcher, int pathIndex = 0, bool enabled = true)
        {
            if (_switchQueued) return;
            _currentStations += enabled ? 1 : -1;
            _currentStations = Mathf.Max(_currentStations, 0);
            StartCoroutine(DoSwitchCheck(true, enabled, pathIndex));
        }

        private IEnumerator DoSwitchCheck(bool stationCall = false, bool enabled = true, int pathIndex = 0)
        {
            while (_currentPointIndex != 0 || _currentIdleTime > 0)
            {
                yield return null;
            }

            _currentPointIndex = 0;
            _originalTargetDistance = Vector3.Distance(transform.position, _moveTargets[0].position);
            if (stationCall)
            {
                _movePathDict.TryGetValue((uint)pathIndex, out MovePath path);
                if (!enabled)
                {
                    _pathDict.TryGetValue(_previousSwitchType, out _moveTargets);
                    yield break;
                }
                if (path.RequiredStations > _currentStations)
                {
                    yield break;
                }
                _pathDict.TryGetValue((uint)pathIndex, out _moveTargets);
                _currentSwitchType = (uint)pathIndex;

            }
            else
            {
                _pathDict.TryGetValue(_currentSwitchType, out _moveTargets);
            }
            _switchQueued = false;
        }

        private void FixedUpdate()
        { // Using FixedUpdate so that it moves the platform in time with the physics engine to prevent awkward jitter for the player.
            float distance = Vector3.Distance(transform.position, _moveTargets[_currentPointIndex].position);
            if (distance <= 0.001f && _currentIdleTime <= 0)
            { //distance <= 0.05f
                transform.position = _moveTargets[_currentPointIndex].position;
                if (_matchTargetRotation) transform.rotation = _moveTargets[_currentPointIndex].rotation;
                _currentIdleTime = _stationaryTime;
                if (_reverseDirection)
                {
                    if (_currentPointIndex - 1 < 0)
                    {
                        _reverseDirection = false;
                        _currentPointIndex++;
                    }
                    else
                    {
                        _currentPointIndex--;
                    }
                }
                else
                {
                    if (_currentPointIndex + 1 >= _moveTargets.Length)
                    {
                        _currentPointIndex--;
                        _reverseDirection = true;
                    }
                    else
                    {
                        _currentPointIndex++;
                    }
                }
                _originalTargetDistance = Vector3.Distance(transform.position, _moveTargets[_currentPointIndex].position);
                PlayMoveSound();
            }
            if (_currentIdleTime > 0)
            {
                _currentIdleTime -= Time.fixedDeltaTime;
                return;
            }
            if (_matchTargetRotation)
            {
                transform.rotation = Quaternion.Slerp(transform.rotation, _moveTargets[_currentPointIndex].rotation, _platformRotationSpeed * Time.fixedDeltaTime);
            }
<<<<<<< HEAD
            if (_easingStyle == PlatformEasingStyle.Linear) {
=======
            if (_easingStyle == PlatformEasingStyle.Linear)
            {
                _platformActivated = true;

>>>>>>> Production
                transform.position = Vector3.MoveTowards(transform.position, _moveTargets[_currentPointIndex].position, _platformSpeed * Time.fixedDeltaTime);
            }
            else
            { //Slow speed down depending on distance from target. Once they're around 75% of the way, slow down
                float perc = (distance / _originalTargetDistance) * 100;
                transform.position = Vector3.Lerp(transform.position, _moveTargets[_currentPointIndex].position, perc > 0.25f ? _platformSpeed * Time.fixedDeltaTime : (_platformSpeed * 0.3f) * Time.fixedDeltaTime);
            }
            PerformSquishCheck();
            _previousPosition = transform.position;
        }

        private void LateUpdate() //Attempt to fix the weird physics interavtion with the push-pull block, doesn't seem to affect it. Seems to be related to the movement logic in the push-pull block where the FixedUpdate position it.
        {
            for (int x = 0; x < _lateUpdatCollection.Count; x++)
            {
                _lateUpdatCollection[x].SetParent(transform);
            }
            _lateUpdatCollection.Clear();
            for (int x = 0; x < _lateUpdateRemoval.Count; x++)
            {
                _lateUpdateRemoval[x].SetParent(null);
            }
            _lateUpdateRemoval.Clear();
        }

        private void OnTriggerEnter(Collider other)
        {
            if (other.transform.parent != null && other.transform.parent.CompareTag("Player")) return;
            if (other.transform.parent == transform) return;
            //other.transform.SetParent(transform);
            _lateUpdatCollection.Add(other.transform);
            _isOnPlatform = true;
        }

        private void OnTriggerExit(Collider other)
        {
            if (other.transform.parent != null && other.transform.parent.CompareTag("Player")) return;
            //if (!other.gameObject.CompareTag("Player")) return;
            if (other.transform.parent != transform) return;
            //other.transform.SetParent(null);
            _lateUpdateRemoval.Add(other.transform);

            if (_movingSound != null) _movingSound.Stop();
            _isOnPlatform = false;

        }

        private void PerformSquishCheck()
        {
            if (_previousPosition == transform.position || !_performSquishChecks) return;
            RaycastHit[] hits = Physics.BoxCastAll(transform.position, new Vector3(transform.localScale.x * 0.45f, transform.localScale.y * 0.5f, transform.localScale.z * 0.45f), Vector3.down, transform.rotation, transform.localScale.y, LayerMask.GetMask("Player", "Interactable"));
            for (int x = 0; x < hits.Length; x++)
            {
                Transform obj = hits[x].transform.transform;
                if (obj.gameObject.layer == LayerMask.NameToLayer("Player") && !obj.CompareTag("Player")) continue;
                if (obj.transform.parent != null) continue;
                obj.position = transform.position + (Vector3.up * (transform.localScale.y / 2 + obj.localScale.y / 2));
            }
        }

<<<<<<< HEAD
        void PlayMoveSound() 
        {
            if (_movingSound == null) return;
            if (_isOnPlatform == true) 
=======
        // additional checks are there to ensure that the sound onlt plays when stood on platform 
        // and the platform is not moving 
        void PlayMoveSound()
        {
            if (_movingSound == null) return;
            if (_isOnPlatform == true && _platformActivated == true)
>>>>>>> Production
            {
                _movingSound.Play();
                return;
            }
            _movingSound.Stop();
<<<<<<< HEAD


=======
            _platformActivated = false;
>>>>>>> Production
        }
    }
}