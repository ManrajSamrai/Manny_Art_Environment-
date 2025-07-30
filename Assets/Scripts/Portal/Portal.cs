// -----------------------------------------------------------------------------
// File: [Tongue_Grapple]
// Author: [Callum Hadley]
// Contributors: [Callum Hadley] , Szymon N
// Created: [16/06/2025]
// Description: [Allows players to use portals to access different parts of the map]
// 
// Unity Version: [6000.0.030f1]
// Project: [Lost Realms]
// Date last modified: 29/07/2025
// Last modified by: Szymon N
//
// -----------------------------------------------------------------------------

using LostRealms.Level;
using System.Collections;
using UnityEngine;

public enum PortalColor
{
    Red,
    Blue,
    Green,
    Yellow,
    Orange,
    Pink,
    Purple,
    None,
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

    [Header("Teleport Delay Settings")]
    [SerializeField, Tooltip("Time in seconds before the player appears at the destination")]
    private float teleportDelay = 1f;

    private bool isActive = false;
    private Renderer portalRenderer;
    private Color inactiveColor = Color.grey; // Grey when inactive
    private Color activeColor;
    public static Portal LastActivatedPortal { get; private set; } // mark the last activated portal

    private Tongue_Grapple tongueGrapple;

    private void Start()
    {
        portalRenderer = GetComponent<Renderer>();
        // Set activeColor based on portalColor
        activeColor = GetColorFromPortalColor(portalColor);

        tongueGrapple = Object.FindFirstObjectByType<Tongue_Grapple>();

        if (portalColor == PortalColor.None)
        {
            ActivatePortal();
        }
        else
        {
            SetInactiveState();
        }
    }

    private void SetInactiveState()
    {
        isActive = false;
        if (portalRenderer != null)
        {
            portalRenderer.material.color = inactiveColor;
        }
    }

    public void ActivatePortal()
    {
        isActive = true;
        if (portalRenderer != null)
        {
            portalRenderer.material.color = activeColor;
        }

        if (portalColor != PortalColor.None)
        {
            LastActivatedPortal = this;
        }
    }

    public void DeactivatePortal()
    {
        isActive = false;
        if (portalRenderer != null)
        {
            portalRenderer.material.color = inactiveColor;
        }
    }

    private Color GetColorFromPortalColor(PortalColor color)
    {
        switch (color)
        {
            case PortalColor.Red: return Color.red;
            case PortalColor.Blue: return new Color(83f / 255f, 219f / 255f, 255f / 255f);
            case PortalColor.Green: return Color.green;
            case PortalColor.Yellow: return Color.yellow;
            case PortalColor.Orange: return new Color(1f, 0.647f, 0f);
            case PortalColor.Pink: return new Color(1f, 0.41f, 0.71f);
            case PortalColor.Purple: return new Color(0.5f, 0f, 0.5f);
            default: return Color.white;
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!isActive) return;

        Transform destination = teleportDestination;

        if (portalColor == PortalColor.None)
        {
            if (LastActivatedPortal != null)
            {
                destination = LastActivatedPortal.teleportDestination;
            }
        }

        if (destination == null) return;

        // Detach grapple immediately if applicable         
        if (tongueGrapple != null)
        {
            tongueGrapple.DetachIfAttached(other.gameObject);
        }

        if (other.CompareTag("Player"))
        {
            StartCoroutine(TeleportWithDelay(other.gameObject, destination));
        }
        else if (other.CompareTag("Object"))
        {
            other.transform.position = destination.position;
        }
    }

    private IEnumerator TeleportWithDelay(GameObject target, Transform destination)
    {
        Rigidbody_Player_Controller playerController = target.GetComponent<Rigidbody_Player_Controller>();
        if (playerController != null)
        {
            playerController.FreezeControls();
        }

        // Disable renderers
        Renderer[] renderers = target.GetComponentsInChildren<Renderer>();
        foreach (Renderer rend in renderers)
            rend.enabled = false;

        // Disable child game objects
        Transform torch = target.transform.Find("Torch");
        Transform fire = torch != null ? torch.Find("Fire") : null;
        ParticleSystem fireParticles = fire != null ? fire.GetComponent<ParticleSystem>() : null;
        
        // Check if fire was playing before teleport
        bool wasFirePlaying = fireParticles != null && fireParticles.isPlaying;

        // Disable visuals
        if (torch != null)
        {
            torch.gameObject.SetActive(false);
        }
        Light light = torch != null ? torch.GetComponentInChildren<Light>() : null;
        bool wasLightEnabled = light != null && light.enabled;
        if (light != null) light.enabled = false;

        // Disable CharacterController if player
        CharacterController cc = target.GetComponent<CharacterController>();
        if (cc != null) cc.enabled = false;

        // Hide Line Renderer
        LineRenderer line = target.GetComponentInChildren<LineRenderer>();
        if (line != null) line.positionCount = 0;

        // Wait delay
        yield return new WaitForSeconds(teleportDelay);

        // Move to destination
        target.transform.position = destination.position;

        // Re enable player movement after all visuals are restored
        if (playerController != null) playerController.ResumeControls();

        // Re enable renderers
        foreach (Renderer rend in renderers)
            rend.enabled = true;

        // Re enable child game objects
        if (torch != null) torch.gameObject.SetActive(true);

        // Re enable light if it was on
        if (light != null && wasLightEnabled) light.enabled = true;

        // Re enable fire if it was playing
        if (fireParticles != null)
        {
            if (wasFirePlaying) fireParticles.Play();
            else fireParticles.Stop();
        }

        // Reactivate CharacterController
        if (cc != null) 
            cc.enabled = true;
        if (line != null) 
            line.enabled = true;
    }

    public static void ActivateMatchingPortals(Core_Colour coreColor)
    {
        // This relies on both enums having identical names for their values
        PortalColor portalColor = (PortalColor)System.Enum.Parse(typeof(PortalColor), coreColor.ToString());

        // Find all portal objects in the scene
        Portal[] allPortals = FindObjectsByType<Portal>(FindObjectsSortMode.None);
        foreach (Portal portal in allPortals)
        {
            if (portal.portalColor == portalColor) // If this portal's colour matches the converted core colour, actiavte the portal
            {
                portal.ActivatePortal();
            }
        }
    }

    public static void DeactivateMatchingPortals(Core_Colour coreColor)
    {
        PortalColor portalColor = (PortalColor)System.Enum.Parse(typeof(PortalColor), coreColor.ToString());

        Portal[] allPortals = FindObjectsByType<Portal>(FindObjectsSortMode.None);
        foreach (Portal portal in allPortals)
        {
            if (portal.portalColor == portalColor) // If this portal's colour matches the converted core colour, actiavte the portal
            {
                portal.DeactivatePortal();
            }
        }
    }
}
