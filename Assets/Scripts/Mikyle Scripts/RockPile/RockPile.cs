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
// Date last modified: [24/07/25]
// Last modified by: [Mikyle Yakub]
//
// -----------------------------------------------------------------------------

using LostRealms.Items;
using LostRealms.Player;
using UnityEngine;

namespace LostRealms.Level
{
    public class RockPile : MonoBehaviour, IInteractable
    {
        [SerializeField, Tooltip("Which object is the rock")] GameObject rock;
        [SerializeField, Tooltip("Number of rocks that this pile contains")] int numberOfRocks;
        [SerializeField, Tooltip("Minimum scale that this pile can reach before it stops scaling")] Vector3 minimumScale;
        [SerializeField, Range(0.1f, 1), Tooltip("After a scale is determined, this value is multiplied into it.\n\nIt can be used to control the amount that the pile is scaled")] float scalarValue = 0.3f;

        Vector3 scale;
        Snowball rockInstance;
        private void Start()
        {
            if (numberOfRocks < 1) throw new System.DivideByZeroException("Number of rocks cannot be less than 1");
            scale = new Vector3((float)(transform.localScale.x / numberOfRocks), (float)(transform.localScale.y / numberOfRocks), (float)(transform.localScale.z / numberOfRocks)) * scalarValue;
            Debug.Log(scale);
        }

        public void Interact(Player_item_Handler player)
        {
            if (player.HeldItem != null || numberOfRocks == 0) return;
            numberOfRocks--;
            transform.localScale = new Vector3(
                Mathf.Clamp(transform.localScale.x - scale.x, minimumScale.x, float.PositiveInfinity),
                Mathf.Clamp(transform.localScale.y - scale.y, minimumScale.y, float.PositiveInfinity),
                Mathf.Clamp(transform.localScale.z - scale.z, minimumScale.z, float.PositiveInfinity)
            );
            RaycastHit hitInfo;
            Collider col = GetComponent<Collider>();
            Physics.Raycast(transform.position, transform.up * -1, out hitInfo, col.bounds.extents.y + 0.05f);
            if (hitInfo.collider == null)
            {
                transform.localPosition = new Vector3(transform.position.x, transform.position.y - scale.y, transform.position.z);
            }

            player.PickupItem(rockInstance = Instantiate(rock).GetComponent<Snowball>());
            //rockInstance.PickUp(player);

            if (numberOfRocks == 0)
            {
                gameObject.SetActive(false);
            }
        }
    }
}
