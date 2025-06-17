// -----------------------------------------------------------------------------
// File: GrabbablePole 
// Author: Szymon N
// Contributors:
// Created: 02/06/2025
// Description: Keeps track of the poles components and their stats
// 
// Unity Version: 6000.0.50f1
// Project: [Lost Realms]
// 
// Date last modified: 09/06/2025
// Last modified by: Szymon N
//
// -----------------------------------------------------------------------------
using UnityEngine;

public class GrabbablePole : MonoBehaviour
{
    [Header("Grab Points")]
    [SerializeField, Tooltip("Where The tongue grabs onto the pole")]
    public Transform grabPoint;
    [SerializeField, Tooltip("Where the player needs to stand to swing")]
    public Collider triggerCollider;
    public GameObject buttonPrompt;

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
    public void ButtonPromptEnable()
    {
        buttonPrompt.SetActive(true);
    }
    public void ButtonPromptDisable()
    {
        buttonPrompt.SetActive(false);
    }
}
