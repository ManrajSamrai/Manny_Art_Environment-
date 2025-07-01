// -----------------------------------------------------------------------------
// File: [Falling_Platform]
// Author: [Jake Finney]
// Contributors: [Jake Finney]
// Created: [30/05/2025]
// Description: [Basic falling platforms for when the player steps on them.]
// 
// Unity Version: [6000.0.50f1]
// Project: [Lost Realms]
// 
// Date last modified: [20/06/2025]
// Last modified by: [Jake Finney]
//
// -----------------------------------------------------------------------------

using System.Collections;
using UnityEngine;

namespace LostRealms.Level {
    public class Falling_Platform : MonoBehaviour {
        [SerializeField, Tooltip("How long to wait after being stepped on before the platform falls."), Range(0f, 10f)] private float _fallDelay = 1f;
        [SerializeField, Tooltip("How fast the platform will fall after the delay."), Range(0, 30f)] private float _fallSpeed = 1f;
        [SerializeField, Tooltip("How fast the platform will wiggle before falling."), Range(0, 5f)] private float _wiggleSpeed = 1f;
        [SerializeField, Range(0, 1f)] private float _randomRange = 0.15f;
        private bool _isFalling = false;
        private Vector3 _originPos;

        private void Start() {
            _originPos = transform.position;
        }

        private void OnTriggerEnter(Collider other) {
            //Begin counter to fall;
            if (!other.gameObject.CompareTag("Player") || _isFalling) return;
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
            Debug.Log($"Perform fall! Current time: {currentTime} | FallDelay: {_fallDelay}");
            StartCoroutine(DoFall());
        }

        private IEnumerator DoFall() {
            float currentTime = 0;
            while(currentTime < 1f) {
                transform.position += Vector3.down * _fallSpeed * Time.deltaTime;
                currentTime += Time.deltaTime;
                yield return null;
            }
            Destroy(gameObject);
        }

        private Vector3 GetRandomOffset() {
            Vector2 randomCircle = Random.insideUnitCircle * _randomRange;
            return _originPos + new Vector3(randomCircle.x, 0, randomCircle.y);
        }
    }
}