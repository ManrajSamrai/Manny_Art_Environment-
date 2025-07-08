// -----------------------------------------------------------------------------
// File: [Power_Core_Station]
// Author: [Jake Finney]
// Contributors: [Jake Finney]
// Created: [07/07/2025]
// Description: [Objects in charge of having power cores socketed into, charging/discharging them.]
// 
// Unity Version: [6000.0.50f1]
// Project: [Lost Realms]
// 
// Date last modified: [07/07/2025]
// Last modified by: [Jake Finney]
//
// -----------------------------------------------------------------------------

using UnityEngine;
using System;
using System.Collections;

namespace LostRealms.Level
{
    internal enum Door_State
    {
        Open,
        Closed
    }

    public class Door : Switchable_Base
    {
        [SerializeField] private Door_State _state = Door_State.Closed;
        [SerializeField, Range(1f, 10f)] private float _doorSpeed = 5f;
        [SerializeField, Tooltip("The position the door will move to once it enters the closed state.")] private Transform _closedPosition;
        [SerializeField, Tooltip("The position the door will move to once it enters the open state.")] private Transform _openPosition;
        [SerializeField, Range(1, 10), Tooltip("How many switches need to be triggered before this door will open.")] private int _requiredActiveSwitches = 1;
        private Vector3 _originalPosition;
        private Vector3 _targetPosition;
        private Coroutine _moveCoroutine;
        private int _activeSwitches = 0;

        private void Start() {
            _targetPosition = _state == Door_State.Open ? _openPosition.position : _closedPosition.position;
            _moveCoroutine = StartCoroutine(UpdateDoor());
        }

        public override void Switch(object switcher, bool enabled = true)
        {
            _activeSwitches += enabled ? 1 : -1;
            _activeSwitches = Mathf.Clamp(_activeSwitches, 0, _requiredActiveSwitches);
            _state = _activeSwitches >= _requiredActiveSwitches ? Door_State.Open : Door_State.Closed;
            _targetPosition = _activeSwitches >= _requiredActiveSwitches ? _openPosition.position : _closedPosition.position;
            if (_moveCoroutine != null) StopCoroutine(_moveCoroutine);
            _moveCoroutine = StartCoroutine(UpdateDoor());
        }

        private IEnumerator UpdateDoor()
        {
            while (gameObject.activeSelf)
            {
                if (transform.position == _targetPosition) break;
                transform.position = Vector3.MoveTowards(transform.position, _targetPosition, _doorSpeed * Time.deltaTime);
                yield return new WaitForEndOfFrame();
            }
        }
    }
}