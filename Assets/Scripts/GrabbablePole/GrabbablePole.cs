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
    public Transform grabPoint;
    public Collider triggerCollider;
    public GameObject buttonPrompt;

    public bool isSetPole = false;
    public Transform setPoleEndLocation;

    [Header("optional reverse swing location")]
    public Collider returnTriggerCollider;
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
