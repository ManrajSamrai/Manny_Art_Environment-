// -----------------------------------------------------------------------------
// File: GrabbablePole 
// Author: Szymon N, Jake Finney
// Contributors:
// Created: 02/06/2025
// Description: Keeps track of the poles components and their stats
// 
// Unity Version: 6000.0.50f1
// Project: [Lost Realms]
// 
// Date last modified: 04/08/2025
// Last modified by: Jake Finney
//
// -----------------------------------------------------------------------------
using UnityEngine;
using UnityEngine.VFX;

public class GrabbablePole : MonoBehaviour
{
    [Header("Grab Points")]
    [SerializeField, Tooltip("Where The tongue grabs onto the pole")]
    public Transform grabPoint;
    [SerializeField, Tooltip("Where the player needs to stand to swing")]
    public Collider triggerCollider;


    [Header("Set Pole toggle")]
    [SerializeField, Tooltip("Toggle on too set an exact location for the swing")]
    public bool isSetPole = false;
    [SerializeField, Tooltip("Location where the player will end up")]
    public Transform setPoleEndLocation;

    [Header("Optional reverse swing location")]
    [SerializeField, Tooltip("Where the player needs to stand")]
    public Collider returnTriggerCollider;
    [SerializeField, Tooltip("Where the player will end up")]
    public Transform returnEndLocation;

    [Header("Animation")]
    [SerializeField, Tooltip("If true, the arc swing will curve downward instead of upward")]
    public bool useDownwardArc = false;
    public float swingAdjust = 1f;

    [Header("VFX")]
    public VisualEffect _tongueSplat;

    private void Awake()
    {
        if (_tongueSplat != null) _tongueSplat.Stop();
    }
}
