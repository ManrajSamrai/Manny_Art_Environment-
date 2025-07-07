// -----------------------------------------------------------------------------
// File: [Tongue_Grapple]
// Author: [Callum Hadley]
// Contributors: [Callum Hadley]
// Created: [16/06/2025]
// Description: [Once a power core is picked up, it will unlock the colour coded portals]
// 
// Unity Version: [6000.0.030f1]
// Project: [Lost Realms]
// Date last modified: 24/06/2025
// Last modified by: Callum Hadley
//
// -----------------------------------------------------------------------------

using UnityEngine;

public class PowerCore : MonoBehaviour
{
    [Header("What colour is the Power Core?")]
    [SerializeField, Tooltip("Make sure this is the same colour as the portal you want this to work with")]
    public PortalColor coreColor;
    private bool isActivated = false;

    private void OnTriggerEnter(Collider other)
    {
        if (isActivated) return;

        if (other.CompareTag("Player"))
        {
            isActivated = true;
            ActivatePortalsOfColor(coreColor);
            // Optional to disable visuals or destroy power core
            gameObject.SetActive(false);
        }
    }

    private void ActivatePortalsOfColor(PortalColor color)
    {
        Portal[] allPortals = FindObjectsByType<Portal>(FindObjectsSortMode.None);
        foreach (Portal portal in allPortals)
        {
            if (portal.portalColor == color)
            {
                portal.ActivatePortal();
            }
        }
    }
}
