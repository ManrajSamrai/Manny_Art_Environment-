// -----------------------------------------------------------------------------
// File: [Falling_Platform]
// Author: [Jake Finney]
// Contributors: [Jake Finney, Alex Costin]
// Created: [30/05/2025]
// Description: [Basic falling platforms for when the player steps on them.]
// 
// Unity Version: [6000.0.50f1]
// Project: [Lost Realms]
// 
// Date last modified: [05/08/2025]
// Last modified by: [Alex Costin]
//
// Contribution: [Alex Costin did sfx] 
// -----------------------------------------------------------------------------
using FMODUnity;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace LostRealms.Level {
    public class Falling_Platform : MonoBehaviour {
        [SerializeField, Tooltip("How long to wait after being stepped on before the platform falls."), Range(0f, 10f)] private float _fallDelay = 1f;
        [SerializeField, Tooltip("How fast the platform will fall after the delay."), Range(0, 30f)] private float _fallSpeed = 1f;
        [SerializeField, Tooltip("How fast the platform will wiggle before falling."), Range(0, 5f)] private float _wiggleSpeed = 1f;
        [SerializeField, Range(0, 1f)] private float _randomRange = 0.15f;
        [SerializeField] private bool _canRespawn = true;
        [SerializeField, Range(0, 5f)] private float _respawnDelay = 2f;
        private Renderer _renderer;
        private bool _isFalling = false;
        private Vector3 _originPos;
        private List<Collider> _colliders;

        //sfx

        StudioEventEmitter _platformSound;
        private void Start() {
            _originPos = transform.position;
            _platformSound = GetComponentInChildren<StudioEventEmitter>();
            _renderer = GetComponent<Renderer>();
            _colliders = new List<Collider>();
            foreach (Collider coll in GetComponents<Collider>())
            {
                _colliders.Add(coll);
                break;
            }
        }

        private void OnTriggerEnter(Collider other) {
            //Begin counter to fall;

            if (!other.gameObject.CompareTag("Player") || _isFalling) return;
            PlayPlatformSound(0);
            _isFalling = true;
            StartCoroutine(DoWiggle());
        }

        private IEnumerator DoWiggle() {
            float currentTime = 0;
            Vector3 targetPos = GetRandomOffset();
            bool isReturning = false;

            while (currentTime < _fallDelay){ //&& Vector3.Distance(transform.position, originPos) < 0.1f) {
                currentTime += Time.deltaTime;
                if (currentTime >= _fallDelay) isReturning = true;
                if (isReturning) {
                    if(Vector3.Distance(transform.position, _originPos) > 0.1f) {
                        transform.position = Vector3.MoveTowards(transform.position, _originPos, _wiggleSpeed * Time.deltaTime);
                    } else {
                        isReturning = false;
                        targetPos = GetRandomOffset();
                    }
                } else {
                    if(Vector3.Distance(transform.position, targetPos) > 0.1f) {
                        transform.position = Vector3.MoveTowards(transform.position, targetPos, _wiggleSpeed * Time.deltaTime);
                    } else {
                        isReturning = true;
                    }
                }
                yield return null;//new WaitForSeconds(0.1f);
            }
 
            PlayPlatformSound(1);
            StartCoroutine(DoFall());
        }

        private void ToggleColliders(bool enable)
        {
            foreach(Collider coll in _colliders)
            {
                coll.enabled = enable;
            }
        }

        private IEnumerator DoFall() {
            float currentTime = 0;
            if (_canRespawn) StartCoroutine(DoRespawn());

            ToggleColliders(false);
            while(currentTime < 1f) {
                transform.position += Vector3.down * _fallSpeed * Time.deltaTime;
                currentTime += Time.deltaTime;
                yield return null;
            }
            _renderer.enabled = false;
            if (!_canRespawn) Destroy(gameObject);
            //Destroy(gameObject);
        }

        private IEnumerator DoRespawn()
        {
            yield return new WaitForSeconds(_respawnDelay);
            _isFalling = false;
            transform.position = _originPos;
            _renderer.enabled = true;
            ToggleColliders(true);
        }

        private Vector3 GetRandomOffset() {
            Vector2 randomCircle = Random.insideUnitCircle * _randomRange;
            return _originPos + new Vector3(randomCircle.x, 0, randomCircle.y);
        }
        
        void PlayPlatformSound(float transition) 
        {
            if(_platformSound == null) { return; }
            
            _platformSound.Play();
            _platformSound.EventInstance.setParameterByName("Transition", transition);


        }
    }
}