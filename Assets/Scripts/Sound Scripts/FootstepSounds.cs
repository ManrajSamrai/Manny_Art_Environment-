// -----------------------------------------------------------------------------
// File: [FootstepSounds]
// Author: [Alex Costin]
// Contributors: [Alex Costin, Mattia Colombo]
// Created: [30/06/2025]
// Description: [Plays Koas footsteps]
// 
// Unity Version: [6000.0.50f1]
// Project: [Lost Realms]
// 
// Date last modified: [18/07/2025]
// Last modified by: [Alex Costin]
//
// -----------------------------------------------------------------------------

using UnityEngine;
using FMODUnity;

[RequireComponent(typeof(Animator))]
public class FootstepSounds : MonoBehaviour //Make it set movement speed to always be x value when holding an item of a higher weight type than Light
{

    // temporary - Itsa me Mattia
    private Animator _animator;
    private Rigidbody _rb;

    // necssary for sfx to play
    [HideInInspector] public StudioEventEmitter FootstepEvent;
    bool _isOnSurface = false;
    private SurfaceMaterial.Material _currentFootstepMaterial;

    private void Awake()
    {
        _animator = GetComponent<Animator>();
        _rb = GetComponent<Rigidbody>();
        FootstepEvent = GetComponent<StudioEventEmitter>();
    }

    /*private void Start()
    {
        currentFootstepMaterial = SurfaceMaterial.Material.Wood;
    }*/

    private void FixedUpdate()
    {

        // TEMPORARY
        // This should be handled by animation scripts instead of doing it here!
        _animator.SetFloat("speed", _rb.linearVelocity.magnitude);

    }

    private void OnCollisionEnter(Collision collision)
    {
        // determines if the surface the player is stood on has the "SurfaceMaterial" component
        if (collision.collider.TryGetComponent<SurfaceMaterial>(out SurfaceMaterial surfaceMaterial))
        {
            _currentFootstepMaterial = surfaceMaterial.SurfaceType;
            _isOnSurface = true;
            
        }


    }

    private void OnCollisionExit(Collision collision)
    {


        if (collision.collider.TryGetComponent<SurfaceMaterial>(out SurfaceMaterial surfaceMaterial))
        {
            

            FootstepEvent.Stop();

        }


    }
    
    // null check for footstep sfx
    void FootstepCheck()
    {
        if (FootstepEvent != null)
        {
            FootstepEvent.Play();

        }

    }

    public void PlayFootstepSound()
    {
        // Check what surface you're standing on

        if (_isOnSurface)
        {

            FootstepCheck();
            FootstepEvent.EventInstance.setParameterByNameWithLabel("Material", _currentFootstepMaterial.ToString());
            Debug.Log(_currentFootstepMaterial.ToString());
        }
    }





}
