using FMODUnity;
using System.Collections;
using UnityEngine;
// -----------------------------------------------------------------------------
// File: [IdleSound]
// Author: [Alex Costin]
// Contributors: [Alex Costin]
// Created: [15/07/25]
// Description: [plays koa idle sound]
// 
// Unity Version: [6000.0.50f1]
// Project: [Lost Realms]
// 
// Date last modified: [15/07/25]
// Last modified by: [Alex Costin]
//
// -----------------------------------------------------------------------------
public class IdleSound : MonoBehaviour
{
    StudioEventEmitter _idleSoundEmitter;

    Transform _playerStill;

    bool _isPlaying = true;

    private void Awake()
    {
        _idleSoundEmitter = GetComponent<StudioEventEmitter>();
        _playerStill = GetComponentInParent<Transform>();
    }

    public IEnumerator IdleState() 
    {


        yield return new WaitForSeconds(2);
        PlayIdleSound();
    
    }

    void PlayIdleSound() 
    {
        if (_idleSoundEmitter != null)
        {
            _idleSoundEmitter.Play();
        }
    }

    private void Update()
    {
        if (_isPlaying == true)
        {
            IsStill();
            _isPlaying = false;

        }
    }

    void IsStill() 
    {
        //TO DO: fix condition
        if (_playerStill.hasChanged) 
        {
            StartCoroutine(IdleState());
            return;
        }
        StopCoroutine(IdleState());
        _isPlaying = true;

    }


}
