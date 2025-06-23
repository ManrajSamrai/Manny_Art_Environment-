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
    public Minecart targetMinecart;
    public Transform[] alternatePath;

    private void OnDrawGizmos()
    {
        if (alternatePath == null || alternatePath.Length == 0) return;

        Gizmos.color = Color.green;
        for (int i = 0; i < alternatePath.Length - 1; i++)
        {
            Gizmos.DrawLine(alternatePath[i].position, alternatePath[i + 1].position);
        }
    }
    public void TryActivate(MinecartInteraction interaction)
    {
        if (interaction != null && interaction.IsInCart() && targetMinecart != null)
        {
            targetMinecart.SwapPath(alternatePath);
            Debug.Log("Minecart lever triggered! Swapped path.");
        }
    }
}
