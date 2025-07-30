
// -----------------------------------------------------------------------------
// File: SocketPortal
// Author: Szymon N
// Contributors:
// Created: [29/07/2025]
// Description: Links portals to sockets
// 
// Unity Version: [6000.0.50f1]
// Project: [Lost Realms]
// 
// Date last modified: [29/07/2025]
// Last modified by: Szymon N
//
// -----------------------------------------------------------------------------
using LostRealms.Level;
using System.Collections;
using System.Linq;
using UnityEngine;

public class SocketPortal : MonoBehaviour
{
    [Header("Socket Reference")]
    [SerializeField] private PowerCoreAnySocket assignedSocket;
    [SerializeField] private Transform spawnPoint;
    public Transform SpawnPoint => spawnPoint;
    [Header("Visuals")]
    [SerializeField] private Renderer portalRenderer;
    [SerializeField] private Color inactiveColour = Color.grey;


    public Core_Colour CurrentColour { get; private set; } = Core_Colour.None;

    private void Start()
    {
        CurrentColour = Core_Colour.None;
        UpdatePortalColour();
    }

    private void Update()
    {
        Core_Colour newColour = assignedSocket.GetInsertedCoreColour();
        if (newColour != CurrentColour)
        {
            CurrentColour = newColour;
            UpdatePortalColour();
        }
    }

    private void UpdatePortalColour()
    {
        if (portalRenderer == null) return;

        if (CurrentColour == Core_Colour.None)
            portalRenderer.material.color = inactiveColour;
        else
            portalRenderer.material.color = GetUnityColour(CurrentColour);
    }

    private Color GetUnityColour(Core_Colour colour)
    {
        return colour switch
        {
            Core_Colour.Red => Color.red,
            Core_Colour.Blue => new Color(0.32f, 0.86f, 1f),
            Core_Colour.Green => Color.green,
            Core_Colour.Yellow => Color.yellow,
            Core_Colour.Orange => new Color(1f, 0.65f, 0f),
            Core_Colour.Pink => new Color(1f, 0.41f, 0.71f),
            Core_Colour.Purple => new Color(0.5f, 0f, 0.5f),
            _ => inactiveColour,
        };
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;
        if (CurrentColour == Core_Colour.None) return;

        StillPortal destination = FindMatchingStillPortal();
        if (destination != null)
        {
            StartCoroutine(TeleportPlayerWithDelay(other.gameObject, destination.SpawnPoint.position));
        }
    }

    private IEnumerator TeleportPlayerWithDelay(GameObject player, Vector3 destination)
    {
        TogglePlayerVisibility(player, false);
        TogglePlayerMovement(player, false);

        yield return new WaitForSeconds(1f);

        player.transform.position = destination;

        TogglePlayerVisibility(player, true);
        TogglePlayerMovement(player, true);
    }
    private void TogglePlayerVisibility(GameObject player, bool isVisible)
    {
        Renderer[] renderers = player.GetComponentsInChildren<Renderer>();
        foreach (var rend in renderers)
            rend.enabled = isVisible;
    }

    private void TogglePlayerMovement(GameObject player, bool isEnabled)
    {
        var movement = player.GetComponent<Rigidbody_Player_Controller>(); 
        if (movement != null)
            movement.enabled = isEnabled;
    }

    private StillPortal FindMatchingStillPortal()
    {
        StillPortal[] portals = Object.FindObjectsByType<StillPortal>(FindObjectsSortMode.None);
        foreach (var portal in portals)
        {
            if (portal.MatchingColour == CurrentColour)
                return portal;
        }
        return null;
    }
}