using System;
using System.Collections;
using UnityEngine;

public class Player_Health : MonoBehaviour
{
    // -----------------------------------------------------------------------------
    // File: [Player_Health]
    // Author: [George Barrett]
    // Contributors: [George Barrett, Jake Finney]
    // Created: [08/07/25]
    // Description: [Script to detect players lives]
    // 
    // Unity Version: [6000.0.50f1]
    // Project: [Lost Realms]
    // 
    // Date last modified: [04/08/25]
    // Last modified by: [George Barrett]
    // Note: Added dmg fullscreen effect for when Koa takes damage.
    // -----------------------------------------------------------------------------
        
    private Vector3 _respawnLocation;
    [SerializeField]
    private int _totalHits;
    [HideInInspector]public int _remainingHits;

    [SerializeField]
    private float _invulnerableTimer;
    private float _invulnerableTimeRemaining;

    [SerializeField]
    private Hat_Script _hatScript;

    private Rigidbody_Player_Controller _playerScript;

    [Header("Damage VFX")]
    [SerializeField] private float _minIntensity = 0.5f;
    [SerializeField] private float _maxIntensity = 0.83f;
    [SerializeField] private Material _dmgMaterial;
    private Coroutine _dmgAnimateCoroutine;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Vector3 _startPos = transform.position;
        _respawnLocation = _startPos;

        _playerScript = GetComponent<Rigidbody_Player_Controller>();

        _remainingHits = _totalHits;

        if(_hatScript == null)
        {
            _hatScript = GetComponentInChildren<Hat_Script>();
        }

    }
    
    private void FixedUpdate()
    {
        if(_invulnerableTimeRemaining > 0)
        {
            _invulnerableTimeRemaining -= Time.deltaTime;
        }
    }

    /// <summary>
    /// Public funtion to register when the player takes damage
    /// </summary>
    public void PlayerTakeDamage()
    {
        if(_invulnerableTimeRemaining <= 0)
        {
            _remainingHits--;
            CheckPlayerHits();
            InvulnerableTimerReset();
            if (_dmgAnimateCoroutine != null) StopCoroutine(_dmgAnimateCoroutine);
            _dmgAnimateCoroutine = StartCoroutine(AnimateOuchEffect());
        }                
    }

    private void CheckPlayerHits()
    {
        if (_remainingHits <= 0)
        {
            PlayerRespawn();
        }
        else
        {
            if(_hatScript != null)
            {
                _hatScript.HatFallOff();
            }
        }
    }

    private void PlayerRespawn()
    {
        _remainingHits = _totalHits;
        //TODO: Work out how to respawn player
        _playerScript.Respawn(_respawnLocation);
        if(_hatScript != null)
        {
            _hatScript.CheckHatDespawn();
            _hatScript.RespawnHat();
        }
        if (_dmgAnimateCoroutine != null) StopCoroutine(_dmgAnimateCoroutine);
        if (_dmgMaterial != null) _dmgMaterial.SetFloat("_VignetteIntensity", _minIntensity);
    }

    private void InvulnerableTimerReset()
    {
        _invulnerableTimeRemaining = _invulnerableTimer;
    }

    /// <summary>
    /// Checks current state of hat
    /// </summary>
    /// <returns> Returns true if collected, false if ignored </returns>
    public bool CheckHatState() 
    {
        if(_remainingHits == 1)
        {
            _hatScript.CheckHatDespawn();
            _hatScript.RespawnHat();
            _remainingHits = _totalHits;
            return true;
        }
        else
        {
            return false;
        }
    }

    private IEnumerator AnimateOuchEffect() {
        if (_dmgMaterial == null) {
            Debug.Log($"No material assigned to the player damage fullscreen effect on the Player_Health component!");
            yield break;
        }
        float currentIntensity = _minIntensity;
        while (currentIntensity < _maxIntensity) {
            currentIntensity += 0.01f;
            _dmgMaterial.SetFloat("_VignetteIntensity", currentIntensity);
            yield return null;
        }
        yield return new WaitForSeconds(0.5f);
        while (currentIntensity > _minIntensity) {
            currentIntensity -= 0.01f;
            _dmgMaterial.SetFloat("_VignetteIntensity", currentIntensity);
            yield return null;
        }
    }
}
