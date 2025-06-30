// -----------------------------------------------------------------------------
// File: MinecartInteraction
// Author: Szymon N
// Contributors:
// Created: 20/06/2025
// Description: Allows the player to switch minecart tracks
// 
// Unity Version: 6000.0.50f1
// Project: [Lost Realms]
// 
// Date last modified: 23/06/2025
// Last modified by: Szymon N
//
// -----------------------------------------------------------------------------
using UnityEngine;

public class MinecartLever : MonoBehaviour
{
    [SerializeField, Tooltip("Which minecart the lever will affect")]
    public Minecart targetMinecart;
    [SerializeField, Tooltip("New waypoints once the lever is hit")]
    public Transform[] alternatePath;

    public void TryActivate(MinecartInteraction interaction)
    {
        if (interaction != null && interaction.IsInCart() && targetMinecart != null)
        {
            targetMinecart.SwapPath(alternatePath);
            Debug.Log("Minecart lever triggered");
        }
    }
}
