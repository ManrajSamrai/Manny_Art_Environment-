// -----------------------------------------------------------------------------
// File: [Tongue_Grapple]
// Author: [Callum Hadley]
// Contributors: [Callum Hadley]
// Created: [03/06/2025]
// Description: [Allows players to use portals to access different parts of the map]
// 
// Unity Version: [6000.0.030f1]
// Project: [Lost Realms]
// Date last modified: 23/06/2025
// Last modified by: Callum Hadley
//
// -----------------------------------------------------------------------------

using UnityEngine;

public enum PortalColor
{
    Red,
    Green,
    Yellow,
    Blue,
    Pink,
    Purple,
    // Add more below if needed
}
public class Portal : MonoBehaviour
{
    [Header("What colour is the Portal?")]
    [SerializeField, Tooltip("Displays the colour of the portal")]
    public PortalColor portalColor;

    [Header("This is where the player will teleport to")]
    [SerializeField, Tooltip("Drag and drop your empty game object in here that you have created")]
    public Transform teleportDestination; // Assign in inspector

    private bool isActive = false;
    private Renderer portalRenderer;
    private Color inactiveColor = Color.grey; // Grey when inactive
    private Color activeColor;

    private Tongue_Grapple tongueGrapple;

    private void Start()
    {
        portalRenderer = GetComponent<Renderer>();
        // Set activeColor based on portalColor
        activeColor = GetColorFromPortalColor(portalColor);

        SetInactiveState();

        tongueGrapple = Object.FindFirstObjectByType<Tongue_Grapple>();
    }

    private void SetInactiveState()
    {
        isActive = false;
        if (portalRenderer != null)
        {
            portalRenderer.material.color = activeColor;
        }
    }

    public void ActivatePortal()
    {
        isActive = true;
        if (portalRenderer != null)
        {
            portalRenderer.material.color = activeColor;
        }
    }

    private Color GetColorFromPortalColor(PortalColor color)
    {
        switch (color)
        {
            case PortalColor.Red: return Color.red;
            case PortalColor.Green: return Color.green;
            case PortalColor.Yellow: return Color.yellow;
            default: return Color.white;
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!isActive) return;

        // Move object to destination
        if (other.CompareTag("Player"))
        {
            CharacterController cc = other.GetComponent<CharacterController>();
            if (cc != null)
            {
                cc.enabled = false; // Disable controller to prevent override
                other.transform.position = teleportDestination.position; // Then teleport
                cc.enabled = true; // Re-enable controller
            }
            else
            {
                other.transform.position = teleportDestination.position;
            }
        }
        else if (other.CompareTag("Object"))
        {
            other.transform.position = teleportDestination.position;
        }

        // If tongue is pulling this object, detach it
        if (tongueGrapple != null)
        {
            tongueGrapple.DetachIfAttached(other.gameObject);
        }
    }
}
