// -----------------------------------------------------------------------------
// File: [Interactable_Lever]
// Author: [Jake Finney]
// Contributors: [Jake Finney]
// Created: [23/06/2025]
// Description: [Class for any lever objects the player must interact with.]
// 
// Unity Version: [6000.0.50f1]
// Project: [Lost Realms]
// 
// Date last modified: [23/06/2025]
// Last modified by: [Jake Finney]
//
// -----------------------------------------------------------------------------
using LostRealms.Player;
using System.Collections;
using UnityEngine;

namespace LostRealms.Level {
    public enum Lever_Type {

    }
    public class Interactactable_Lever : MonoBehaviour, IInteractable {
        [SerializeField] private Lever_Type _leverType;


        public void Interact(Player_item_Handler player) {
            throw new System.NotImplementedException();
        }
    }
}