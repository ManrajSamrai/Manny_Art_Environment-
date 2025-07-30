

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
<<<<<<< HEAD:Assets/Scripts/Sound Scripts/FootstepSounds.cs
// Date last modified: [04/07/2025]
// Last modified by: [Alex Costin]
=======
// Date last modified: [18/07/2025] 
// Last modified by: [Alex Costin] 
>>>>>>> Production:Assets/Scripts/SoundScripts/FootstepSounds.cs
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
    private StudioEventEmitter footstepEvent;
    bool _isOnSurface = false;

    

    private SurfaceMaterial.Material _currentFootstepMaterial;

    private void Awake()
    {
        _animator = GetComponent<Animator>();
        _rb = GetComponent<Rigidbody>();
        footstepEvent = GetComponent<StudioEventEmitter>();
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


            footstepEvent.Stop();

        }


    }
<<<<<<< HEAD:Assets/Scripts/Sound Scripts/FootstepSounds.cs
=======


    // null check for footstep sfx
    void FootstepCheck()
    {
        if (FootstepEvent == null) { return; }
        FootstepEvent.Play();

>>>>>>> Production:Assets/Scripts/SoundScripts/FootstepSounds.cs




    public void PlayFootstepSound()
    {
        // Check what surface you're standing on
        // Maybe raycast down to the floor?

        if (_isOnSurface)
        {

            footstepEvent.Play();
            footstepEvent.EventInstance.setParameterByNameWithLabel("Material", _currentFootstepMaterial.ToString());
            Debug.Log(_currentFootstepMaterial.ToString());
        }
    }

<<<<<<< HEAD:Assets/Scripts/Sound Scripts/FootstepSounds.cs


=======
>>>>>>> Production:Assets/Scripts/SoundScripts/FootstepSounds.cs
}
