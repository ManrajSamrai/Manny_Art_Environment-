// -----------------------------------------------------------------------------
// File: [SpikeFall]
// Author: [Veronica]
// Contributors: [Veronica]
// Created: [29/05/23]
// Description: [Detects when the player is in range of icespike shakes for 1s falls deals damage]
// 
// Unity Version: [6000.0.37f1]
// Project: [Lost Realms]
// 
// Date last modified: [29/05/23]
// Last modified by: [Veronica]
//
// -----------------------------------------------------------------------------

using System.Collections;
using UnityEngine;

namespace LostRealms.Level.Hazards
{

    public class SpikeFall : MonoBehaviour
    {
        //DETECTION
        [SerializeField] private float _detectionDistance = 5f;

        //FALLING && RESPAWN
        [SerializeField] private float _fallSpeed = 5f;
        public bool _spikeOnGround = false;
        public bool _isFalling = false;

        //SHAKE
        public Vector3 _startPos;
        private float _shakeTimer;
        [SerializeField] private float _shakeDuration = 1f;
        [SerializeField] private AnimationCurve _curve;
        private float _strength;

        [SerializeField] SpikeManager spikeManager;
        private Rigidbody _rb;

        private void Awake()
        {
            _rb = GetComponent<Rigidbody>();
            _startPos = transform.localPosition;
        }
        private void Start()
        {
            _rb.isKinematic = true;
        }
        private void Update()
        {
            if (!_isFalling)
            {
                if (Physics.Raycast(transform.position, Vector3.down, out RaycastHit hit, _detectionDistance))
                {
                    if (hit.transform.CompareTag("Player"))
                    {
                        _isFalling = true;
                        StartCoroutine(Shaking());
                        StartCoroutine(FallAfterDelay());
                    }
                }
            }
        }
        private IEnumerator FallAfterDelay()
        {
            //yield return new WaitForSeconds(delayFall);
            _rb.isKinematic = false;
            _rb.linearVelocity = Vector3.down * _fallSpeed;

            yield return null;
        }

        private IEnumerator Shaking()
        {
            while (_shakeTimer < _shakeDuration)
            {
                _shakeTimer += Time.deltaTime;
                _strength = _curve.Evaluate(_shakeTimer / _shakeDuration);
                transform.localPosition = _startPos + Random.insideUnitSphere * _strength;
                yield return null;
            }
            transform.localPosition = _startPos;
        }

        private void OnTriggerEnter(Collider ground)
        {
            if (_spikeOnGround || !_isFalling) { return; }
            _isFalling = false;
            _spikeOnGround = true;
            _rb.isKinematic = true;
            _shakeTimer = 0;
            spikeManager.Respawner(this);
            gameObject.SetActive(false);
          
        }

        private void OnDrawGizmos()
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawRay(transform.position, Vector3.down * _detectionDistance);
        }
    }

}