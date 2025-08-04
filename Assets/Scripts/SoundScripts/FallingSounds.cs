// -----------------------------------------------------------------------------
// File: [FallingSounds]
// Author: [Alex Costin]
// Contributors: [Alex Costin]
// Created: [14/07/2025]
// Description: [Plays Koas falling and impact sfx]
// 
// Unity Version: [6000.0.50f1]
// Project: [Lost Realms]
// 
// Date last modified: [04/08/2025]
// Last modified by: [Alex Costin]
//
// -----------------------------------------------------------------------------

using FMODUnity;
using UnityEditor.Experimental.Rendering;
using UnityEditor.PackageManager;
using UnityEngine;

[RequireComponent(typeof(Animator))]
public class FallingSounds : MonoBehaviour //Make it set movement speed to always be x value when holding an item of a higher weight type than Light
{

    // temporary - Itsa me Mattia
    private Animator _animator;
    private Rigidbody _rb;

    // necssary for sfx to play
    [SerializeField] StudioEventEmitter _fallingSound, _impactSound;
    FootstepSounds _footstepSounds;
   [HideInInspector] public bool IsFalling = true;
    private SurfaceMaterial.Material _currentImpactMaterial;

    //Fall
    float _initialY, _endY, _fall;

    private void Awake()
    {
        _animator = GetComponent<Animator>();
        _rb = GetComponent<Rigidbody>();
        _footstepSounds = GetComponent<FootstepSounds>();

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
        _endY = transform.position.y;
        _fall = _initialY - _endY;

        if (collision.collider.TryGetComponent<SurfaceMaterial>(out SurfaceMaterial surfaceMaterial))
        {

            _currentImpactMaterial = surfaceMaterial.SurfaceType;

            //  will play the impact sound based on how far the player drops ()
            if (_fall > 5)
            {

                PlayImpactSound();
                _impactSound.EventInstance.setParameterByNameWithLabel("Material", _currentImpactMaterial.ToString());


            }




        }
    }

    private void OnCollisionExit(Collision collision)
    {
        _initialY = transform.position.y;
        //Testing falling
        Ray fallRay = new Ray(transform.position, Vector3.down);

        if (!Physics.Raycast(fallRay, out RaycastHit hit, 5))
        {
            if (IsFalling == true)
            {
                PlayFallingSound(true);
                _footstepSounds.FootstepEvent.Stop();
                return;
            }
            _fallingSound.Stop();


        }
            




    }

    // the two function below perform  null chexhecks to make sure that the mechanics can run if the sounds aren't attached
    public void PlayFallingSound(bool isDescending)
    {

        if (_fallingSound == null) { return; }

        if (isDescending == false) { _fallingSound.Stop(); }

        else { _fallingSound.Play(); }

    }

    public void PlayImpactSound()
    {
        PlayFallingSound(false);
        if (_impactSound == null) { return; }
        _impactSound.Play();
    }

}