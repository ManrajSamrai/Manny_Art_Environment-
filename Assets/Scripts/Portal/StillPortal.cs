// -----------------------------------------------------------------------------
// File: SocketPortal
// Author: Szymon N
// Contributors:
// Created: [29/07/2025]
// Description: Links portals to socket portals
// 
// Unity Version: [6000.0.50f1]
// Project: [Lost Realms]
// 
// Date last modified: [02/08/2025]
// Last modified by: Szymon N
//
// -----------------------------------------------------------------------------
using LostRealms.Level;
using UnityEngine;
using System.Collections;

public class StillPortal : MonoBehaviour
{
   
    [SerializeField] private Core_Colour matchingColour;
    [SerializeField] private Transform spawnPoint;
    [SerializeField] private Renderer portalRenderer;
    public Transform GetSpawnPoint()
    {
        return spawnPoint;
    }
    public Core_Colour MatchingColour => matchingColour;
    public Transform SpawnPoint => spawnPoint;

    private void Start()
    {
        if (portalRenderer != null)
            portalRenderer.material.color = GetUnityColour(matchingColour);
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
            _ => Color.grey,
        };
    }
    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        SocketPortal socketPortal = FindMainPortal();
        if (socketPortal != null && socketPortal.CurrentColour == matchingColour)
        {
            StartCoroutine(TeleportPlayerWithDelay(other.gameObject, socketPortal.SpawnPoint.position));
        }
    }

    private IEnumerator TeleportPlayerWithDelay(GameObject player, Vector3 destination)
    {
        TogglePlayerVisibility(player, false);
        TogglePlayerMovement(player, false);

        yield return new WaitForSeconds(0.5f);

        player.transform.position = destination;

        TogglePlayerVisibility(player, true);
        TogglePlayerMovement(player, true);
    }

    private SocketPortal FindMainPortal()
    {
        SocketPortal[] portals = Object.FindObjectsByType<SocketPortal>(FindObjectsSortMode.None);
        foreach (var portal in portals)
        {
            if (portal.CurrentColour == matchingColour)
                return portal;
        }
        return null;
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

}

