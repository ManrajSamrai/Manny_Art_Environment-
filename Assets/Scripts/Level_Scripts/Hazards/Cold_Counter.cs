// -----------------------------------------------------------------------------
// File: [Cold_Counter]
// Author: [Jake Finney]
// Contributors: [Jake Finney]
// Created: [02/06/2025]
// Description: [Component controlling the temperature/cold mechanic for the ice biome.]
// 
// Unity Version: [6000.0.50f1]
// Project: [Lost Realms]
// 
// Date last modified: [10/06/2025]
// Last modified by: [Jake Finney]
//
// -----------------------------------------------------------------------------
using System.Collections;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace LostRealms.Level.Hazards {
    public class Cold_Counter : MonoBehaviour {
        [SerializeField, Min(0)] private float _buildUpInterval = 0.5f;
        [SerializeField, Min(0)] private float _vignetteFadeInSpeed = 1.5f;
        [SerializeField] private Material _iceFullscreenMaterial;
        [SerializeField] private ScriptableRendererFeature _fullscreenFreezeFeature;
        
        [Header("[== Player related stuff ==]")]
        [SerializeField] private Rigidbody_Player_Controller _player;
        [SerializeField, Range(0f, 1f), Tooltip("The multiplier to apply to the player's speed. Lower value = slower speed.")] private float _movementMultiplier = 0.2f;
        [SerializeField, Tooltip("The last heat source they were near, used to respawn the player in a safe location when they die to the cold.")] private Transform _respawnLocation;
        [SerializeField] private GameObject _playerIceBlock;
        [SerializeField] private Rigidbody _playerRB;
        private int _increaseAmount = 1;
        private const float _voronoiMaxColdIntensity = 2f;
        private const float _vignetteMaxColdIntensity = 1.4f;
        private const float _minHeatVigValue = 0.3f;
        private const float _minHeatVoronValue = 0.3f;
        private const float _minColdVigValue = 0.9f;
        private const float _minColdVoronValue = 0.7f;
        private float _minVigValue = 0.9f;
        private float _minVoronValue = 0.7f;
        private int _voronoiIntensityID = Shader.PropertyToID("_VoronoiIntensity");
        private int _vignetteIntensityID = Shader.PropertyToID("_VignetteIntensity");

        [SerializeField, HideInInspector] private int _currentCold = 0;
        private float _originalPlayerSpeed = 0;
        private bool _enableBuildUp = false;

        private void Awake() {
            _originalPlayerSpeed = _player.MovementSpeed;
            if(_playerRB == null) _playerRB = _player.GetComponent<Rigidbody>();
            _fullscreenFreezeFeature.SetActive(false);
            //_scenePostProcessing.TryGet<Vignette>(out _vignette);
        }

        public void BeginCold(int increaseAmount = 1, float interval = 0.5f) {
            _enableBuildUp = true;
            _buildUpInterval = interval;
            _increaseAmount = increaseAmount;
            _minVigValue = _minColdVigValue;
            _minVoronValue = _minColdVoronValue;
            StartCoroutine(HandleColdBuildup());
        }

        public void EndCold() {
            Debug.Log("End cold called!");
            _enableBuildUp = false;
        }

        public void BeginHeat(int decreaseAmount = 1, float interval = 0.5f) {
            _increaseAmount = decreaseAmount;
            _buildUpInterval = interval;
            _enableBuildUp = true;
            _minVigValue = _minHeatVigValue;
            _minVoronValue = _minHeatVoronValue;
            StartCoroutine(HandleHeatTimer());
        }

        public void UpdateRespawnLocation(Transform respawnLocation) => _respawnLocation = respawnLocation;

        public void EndHeat() {
            _enableBuildUp = false;
        }

        private void LateUpdate() {
            //_vignette.intensity.value = Mathf.Lerp(_vignette.intensity.value, (float)_currentCold / 100, 1 * Time.deltaTime);
            if ((_iceFullscreenMaterial.GetFloat(_voronoiIntensityID) <= _minVoronValue && _iceFullscreenMaterial.GetFloat(_vignetteIntensityID) <= _minVigValue) && !_enableBuildUp) return;
            //Min value for vignette & voronoi intensity: 1. Anything below 1 and it doesn't show up due to the small values
            // voronoiMaxIntensity - minimumValue (1), minValue + (voronoiMax - minValue) * coldPercent
            float lerpedVoronoi = Mathf.Lerp(_iceFullscreenMaterial.GetFloat(_voronoiIntensityID), ((_voronoiMaxColdIntensity - _minVoronValue) * ((float)_currentCold / 100)) + _minVoronValue, _vignetteFadeInSpeed * Time.deltaTime);
            float lerpedVignette = Mathf.Lerp(_iceFullscreenMaterial.GetFloat(_vignetteIntensityID),((_vignetteMaxColdIntensity - _minVigValue) * ((float)_currentCold / 100)) + _minVigValue, _vignetteFadeInSpeed * Time.deltaTime);
            _iceFullscreenMaterial.SetFloat(_voronoiIntensityID, lerpedVoronoi);
            _iceFullscreenMaterial.SetFloat(_vignetteIntensityID, lerpedVignette);
        }

        private IEnumerator HandleHeatTimer() {

            while (_enableBuildUp && _currentCold > 0) {
                yield return new WaitForSeconds(_buildUpInterval);
                _currentCold -= _increaseAmount;
            }
            _enableBuildUp = false;
            _currentCold = Mathf.Clamp(_currentCold, 0, 100);
            if(_currentCold <= 50) {
                _player.MovementSpeed = _originalPlayerSpeed;
            }
            
        }

        private IEnumerator HandleColdBuildup() {
            _fullscreenFreezeFeature.SetActive(true);
            while (_enableBuildUp && _currentCold < 100) {
                yield return new WaitForSeconds(_buildUpInterval);
                if (!_enableBuildUp) break;
                _currentCold += _increaseAmount;
                _currentCold = Mathf.RoundToInt(Mathf.Clamp(_currentCold, 0, 100));
            }
            _enableBuildUp = false;
            _currentCold = Mathf.Clamp(_currentCold, 0, 100);
            if (_currentCold >= 100 && !_player.Respawning) {
                _playerIceBlock.SetActive(true);
                _player.Respawn(new Vector3(_respawnLocation.position.x, _player.transform.position.y, _respawnLocation.position.z), 1);
                //_player.MovementSpeed *= _movementMultiplier;
                //kill player
                Debug.LogWarning("Player died!");
                yield return new WaitForSeconds(1f);
                ResetValues();
                //_playerRB.linearVelocity = Vector3.zero;
                _playerIceBlock.SetActive(false);
            } else {
                _player.MovementSpeed = _originalPlayerSpeed;
            }
        }

        private void ResetValues() {
            _currentCold = 0;
            _iceFullscreenMaterial.SetFloat(_voronoiIntensityID, 0);
            _iceFullscreenMaterial.SetFloat(_vignetteIntensityID, 0);
            _fullscreenFreezeFeature.SetActive(false);
        }

        private void OnDisable() {
            ResetValues();
        }
    }
}