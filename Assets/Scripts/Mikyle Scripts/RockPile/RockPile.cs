// -----------------------------------------------------------------------------
// File: [RockPile]
// Author: [Mikyle Yakub]
// Contributors: [Mikyle Yakub]
// Created: [17/07/25]
// Description: [A pile of rocks that the player can pick up a limited number of rocks from]
// 
// Unity Version: [6000.0.50f1]
// Project: [Lost Realms]
// 
// Date last modified: [23/07/25]
// Last modified by: [Mikyle Yakub]
//
// -----------------------------------------------------------------------------

using LostRealms.Items;
using LostRealms.Level;
using LostRealms.Player;
using UnityEngine;

public class RockPile : MonoBehaviour, IInteractable
{
    [SerializeField]GameObject player;
    [SerializeField]GameObject rock;
    [SerializeField] int numberOfRocks;
    [SerializeField] float[] scales;

    Player_item_Handler itemHandler;
    Snowball rockInstance;
    private void Start()
    {
        if (scales.Length < numberOfRocks) Debug.LogError("There are missing scales for some rocks");
        itemHandler = player.GetComponent<Player_item_Handler>();
    }

    public void Interact(Player_item_Handler player)
    {
        bool useDefault = false;
        bool outsideOfArrayBounds;
        if (itemHandler.HeldItem != null || numberOfRocks == 0) return;
        numberOfRocks--;
        if ((outsideOfArrayBounds = numberOfRocks > scales.Length - 1) || scales[numberOfRocks] <= 0)
        {
            Debug.LogError("Invalid scale specified: " + (outsideOfArrayBounds ? float.NaN : scales[numberOfRocks]).ToString() + "\nDefaulting to 1");
            useDefault = true;
        }
        transform.localScale = transform.localScale * (useDefault ? 1 : scales[numberOfRocks]);
        itemHandler.PickupItem(rockInstance = Instantiate(rock).GetComponent<Snowball>());
        rockInstance.PickUp(itemHandler);

        if (numberOfRocks == 0) Destroy(gameObject);
    }
}
