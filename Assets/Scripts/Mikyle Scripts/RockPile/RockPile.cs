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
using UnityEngine.Rendering;

public class RockPile : MonoBehaviour, IInteractable
{
    [SerializeField]GameObject player;
    [SerializeField]GameObject rock;
    [SerializeField] int numberOfRocks;
    [SerializeField] Vector3 minimumScale;
    [SerializeField][Tooltip("After a scale is determined, this value is multiplied into it. \nIt can be used to control the amount that the pile is scaled")]float scalarValue = 0.3f;

    Vector3 scale;
    Player_item_Handler itemHandler;
    Snowball rockInstance;
    private void Start()
    {
        scale = new Vector3(1f / numberOfRocks, 1f / numberOfRocks, 1f / numberOfRocks) * scalarValue;
        itemHandler = player.GetComponent<Player_item_Handler>();
    }

    public void Interact(Player_item_Handler player)
    {
        if (itemHandler.HeldItem != null || numberOfRocks == 0) return;
        numberOfRocks--;
        transform.localScale = new Vector3(
            Mathf.Clamp(transform.localScale.x - scale.x, minimumScale.x, float.PositiveInfinity),
            Mathf.Clamp(transform.localScale.y - scale.y, minimumScale.y, float.PositiveInfinity),
            Mathf.Clamp(transform.localScale.z - scale.z, minimumScale.z, float.PositiveInfinity)
        );

        itemHandler.PickupItem(rockInstance = Instantiate(rock).GetComponent<Snowball>());
        rockInstance.PickUp(itemHandler);

        if (numberOfRocks == 0) Destroy(gameObject);
    }
}
