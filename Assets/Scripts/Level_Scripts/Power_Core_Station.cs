// -----------------------------------------------------------------------------
// File: [Power_Core_Station]
// Author: [Jake Finney]
// Contributors: [Jake Finney]
// Created: [12/06/2025]
// Description: [Objects in charge of having power cores socketed into, charging/discharging them.]
// 
// Unity Version: [6000.0.50f1]
// Project: [Lost Realms]
// 
// Date last modified: [07/07/2025]
// Last modified by: [Callum Hadley]
//
// -----------------------------------------------------------------------------
using LostRealms.Items;
using LostRealms.Player;
using UnityEngine;

namespace LostRealms.Level {
    public enum Core_Charge {
        Charged,
        Uncharged
    }
    public enum Core_Colour {
        Red,
        Blue,
        Green,
        Yellow,
        Orange,
        Pink,
        Purple,
    }
    [System.Serializable]
    public struct Power_Core_Target {
        [Tooltip("The switch targets for the power core station to attempt to trigger after being socketted.")] public Switchable_Base[] SwitchTargets;
        [Tooltip("The number value to pass to the switch target, such as the path ID if switching a platform's path.")] public int ValueToPass;
    }
    public class Power_Core_Station : MonoBehaviour, IInteractable {
        [SerializeField] private Core_Charge _socketType = Core_Charge.Uncharged;
        [SerializeField] private Core_Colour _requiredCoreColour = Core_Colour.Red;
        [SerializeField] private Transform _socketPosition;
        [SerializeField] private Power_Core_Target[] _switchTargets;
        private Power_Core_Pickup _sockettedCore;
        private Player_item_Handler _player;

        public void Interact(Player_item_Handler player) {
            _player = player;
            if(_sockettedCore != null) {
                //Station has a core, let the player pick it up.
                DropSocketted();
                return;
            }
            if (player.HeldItem == null) return;
            Power_Core_Pickup core = player.HeldItem as Power_Core_Pickup;
            if (core == null || core.Colour != _requiredCoreColour) return; //Returns a null value when the item doesn't have a power_core_pickup component. Prevents other items activating these stations.
            core.ChargeState = _socketType;
            Renderer renderer = core.GetComponent<Renderer>();
            switch (core.ChargeState) {
                case Core_Charge.Uncharged:
                    renderer.material.DisableKeyword("_EMISSION");
                    break;
                case Core_Charge.Charged:
                    renderer.material.EnableKeyword("_EMISSION");
                    break;
            }
            _player.DropItem();
            _sockettedCore = core;
            _sockettedCore.LockedInPlace = true;
            _sockettedCore.transform.parent = transform;
            _sockettedCore.transform.position = _socketPosition.position;

            ActivateMatchingPortals(_requiredCoreColour);

            if (_switchTargets == null || _switchTargets.Length == 0) return;
            for(int x = 0; x < _switchTargets.Length; x++) {
                //_switchTargets[x].Switch(this);
                for (int y = 0; y < _switchTargets[x].SwitchTargets.Length; y++) {
                    _switchTargets[x].SwitchTargets[y].Switch(this, _switchTargets[x].ValueToPass, true);
                }
            }
        }

        private void DropSocketted() {
            if (_player.HeldItem != null) return; //Already holding an item, can't pick up the core
            _sockettedCore.LockedInPlace = false;
            _sockettedCore.transform.parent = null;
            _player.PickupItem(_sockettedCore);
            _sockettedCore = null;

            DeactivateMatchingPortals(_requiredCoreColour);

            if (_switchTargets == null || _switchTargets.Length == 0) return;
            for (int x = 0; x < _switchTargets.Length; x++) {
                //_switchTargets[x].Switch(this);
                for (int y = 0; y < _switchTargets[x].SwitchTargets.Length; y++) {
                    _switchTargets[x].SwitchTargets[y].Switch(this, _switchTargets[x].ValueToPass, false);
                }
            }
        }

        private void ActivateMatchingPortals(Core_Colour coreColor)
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

        private void DeactivateMatchingPortals(Core_Colour coreColor)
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
}