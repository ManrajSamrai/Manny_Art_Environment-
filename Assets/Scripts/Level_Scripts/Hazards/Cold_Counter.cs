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
        #region singleton
        private static Cold_Counter _instance;
        public static Cold_Counter Instance { get => _instance; private set { } }
        #endregion
        [HideInInspector] public bool IsHeatingUp => _isInHeat;
        [Min(0)] private float _buildUpInterval = 0.5f;
        [SerializeField, Range(0f, 10f)] private float _vignetteFadeInSpeed = 1.5f;
        [SerializeField] private Material _iceFullscreenMaterial;
        [SerializeField] private ScriptableRendererFeature _fullscreenFreezeFeature;

        [HideInInspector(), SerializeField, Tooltip("Whether or not the meter will constantly tick up when the player isn't near any heat source")] private bool _isConstant = false;
        [HideInInspector(), SerializeField, Tooltip("How many seconds to wait before increasing the cold meter by _constantIncrement when the player is near no heat source"), Range(0, 5)] private float _constantTickRate = 1f;
        [HideInInspector(), SerializeField, Range(0, 20)] private int _constantIncrement = 1;

        [SerializeField] private Rigidbody_Player_Controller _player;
        [SerializeField, Tooltip("The last heat source they were near, used to respawn the player in a safe location when they die to the cold.")] private Transform _respawnLocation;
        [SerializeField] private GameObject _playerIceBlock;
        private int _increaseAmount = 1;
        #region cold_visual_values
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
        #endregion
        [SerializeField, HideInInspector] private int _currentCold = 0;
        private float _originalPlayerSpeed = 0;
        private bool _enableBuildUp = false;
        private bool _isInHeat = false;

        private void Awake() {
            _instance = this;
            _originalPlayerSpeed = _player.MovementSpeed;
            //_fullscreenFreezeFeature.SetActive(false);
            //_scenePostProcessing.TryGet<Vignette>(out _vignette);
            //_iceFullscreenMaterial.SetFloat(_voronoiIntensityID, _minColdVoronValue);
            //_iceFullscreenMaterial.SetFloat(_vignetteIntensityID, _minVigValue);
            _minVigValue = _minColdVigValue;
            _minVoronValue = _minColdVoronValue;
            StartCoroutine(DoConstantColdTick());
        }

        public void BeginCold(int increaseAmount = 1, float interval = 0.5f) {
            _isInHeat = false;
            _enableBuildUp = true;
            _buildUpInterval = interval;
            _increaseAmount = increaseAmount;
            _minVigValue = _minColdVigValue;
            _minVoronValue = _minColdVoronValue;
            StartCoroutine(HandleColdBuildup());
        }

        public void EndCold() {
            _enableBuildUp = false;
        }

        public void BeginHeat(int decreaseAmount = 1, float interval = 0.5f) {
            _isInHeat = true;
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
            _isInHeat = false;
            _minVigValue = _minColdVigValue;
            _minVoronValue = _minColdVoronValue;
        }

        private IEnumerator DoConstantColdTick() {
            _fullscreenFreezeFeature.SetActive(true);
            while (gameObject.activeSelf) {
                yield return new WaitForSeconds(_constantTickRate);
                //Check for nearby heat sources
                if (_isInHeat || _player.Respawning || !_isConstant) continue;
                _currentCold += _constantIncrement;
                _currentCold = Mathf.RoundToInt(Mathf.Clamp(_currentCold, 0, 100));
                //Check if over 100, if it is kill player
                AttemptPlayerKill();
            }
        }

        private void AttemptPlayerKill() {
            if(_currentCold < 100 ||  _player.Respawning) return;
            _playerIceBlock.SetActive(true);
            _player.Respawn(new Vector3(_respawnLocation.position.x, _player.transform.position.y, _respawnLocation.position.z), 1);
            Debug.LogWarning("Player died!");
            StartCoroutine(HandlePlayerFreeze());
        }

        private IEnumerator HandlePlayerFreeze() {
            yield return new WaitForSeconds(1f);
            ResetValues();
            _playerIceBlock.SetActive(false);
        }

        private void LateUpdate() {
            //_vignette.intensity.value = Mathf.Lerp(_vignette.intensity.value, (float)_currentCold / 100, 1 * Time.deltaTime);
            //Debug.LogWarning($"Voronoi Values: {_iceFullscreenMaterial.GetFloat(_voronoiIntensityID)} | Min: {_minVoronValue} | Vignette Values: {_iceFullscreenMaterial.GetFloat(_vignetteIntensityID)} | Min: {_minVigValue}");
            //if ((_iceFullscreenMaterial.GetFloat(_voronoiIntensityID) <= _minVoronValue && _iceFullscreenMaterial.GetFloat(_vignetteIntensityID) <= _minVigValue)) return; // && !_enableBuildUp
            //Debug.Log("LateUpdate working!");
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
            //_fullscreenFreezeFeature.SetActive(true);
            while (_enableBuildUp && _currentCold < 100) {
                yield return new WaitForSeconds(_buildUpInterval);
                if (!_enableBuildUp) break;
                _currentCold += _increaseAmount;
                _currentCold = Mathf.RoundToInt(Mathf.Clamp(_currentCold, 0, 100));
            }
            _enableBuildUp = false;
            _currentCold = Mathf.Clamp(_currentCold, 0, 100);
            AttemptPlayerKill();
        }

        private void ResetValues() {
            _currentCold = 0;
            _iceFullscreenMaterial.SetFloat(_voronoiIntensityID, 0);
            _iceFullscreenMaterial.SetFloat(_vignetteIntensityID, 0);
            //_fullscreenFreezeFeature.SetActive(false);
        }

        private void OnDisable() {
            ResetValues();
        }
    }
}