

// -----------------------------------------------------------------------------
// File: [Power_Core_Station]
// Author: [Jake Finney]
// Contributors: [Jake Finney, Alex Costin, George Barrett, Callum Hadley]
// Created: [12/06/2025]
// Description: [Objects in charge of having power cores socketed into, charging/discharging them.]
// 
// Unity Version: [6000.0.50f1]
// Project: [Lost Realms]
// 
<<<<<<< HEAD
// Date last modified: [09/07/2025]
// Last modified by: [George Barrett]
//
// -----------------------------------------------------------------------------
=======
// Date last modified: [15/07/2025] 

// Last modified by: [Alex Costin] 
//
// Contribution: [Alex Costin did sfx]  
// -----------------------------------------------------------------------------

using FMODUnity;
>>>>>>> Production
using LostRealms.Items;
using LostRealms.Player;
using UnityEngine;

namespace LostRealms.Level
{
    public enum Core_Charge
    {
        Charged,
        Uncharged
    }
    public enum Core_Colour
    {
        Red,
        Blue,
        Green,
        Yellow,
        Orange,
        Pink,
        Purple,
    }
    [System.Serializable]
    public struct Power_Core_Target
    {
        [Tooltip("The switch targets for the power core station to attempt to trigger after being socketted.")] public Switchable_Base[] SwitchTargets;
        [Tooltip("The number value to pass to the switch target, such as the path ID if switching a platform's path.")] public int ValueToPass;
    }
    public class Power_Core_Station : MonoBehaviour, IInteractable
    {
        [SerializeField] private Core_Charge _socketType = Core_Charge.Uncharged;
        [SerializeField] private Core_Colour _requiredCoreColour = Core_Colour.Red;
        [SerializeField] private Transform _socketPosition;
        [SerializeField] private Power_Core_Target[] _switchTargets;
        private Power_Core_Pickup _sockettedCore;
        private Player_item_Handler _player;

<<<<<<< HEAD
        public void Interact(Player_item_Handler player) {
=======

        private StudioEventEmitter _coreSoundState;

        public void Interact(Player_item_Handler player)
        {
>>>>>>> Production
            _player = player;
            if (_sockettedCore != null)
            {
                //Station has a core, let the player pick it up.
                DropSocketted();
                return;
            }
            if (player.HeldItem == null) return;
            Power_Core_Pickup core = player.HeldItem as Power_Core_Pickup;
            if (core == null || core.Colour != _requiredCoreColour) return; //Returns a null value when the item doesn't have a power_core_pickup component. Prevents other items activating these stations.
            core.ChargeState = _socketType;
            Renderer renderer = core.GetComponent<Renderer>();
<<<<<<< HEAD
            switch (core.ChargeState) {
=======


            switch (core.ChargeState)
            {
>>>>>>> Production
                case Core_Charge.Uncharged:
                    renderer.material.DisableKeyword("_EMISSION");
                    break;
                case Core_Charge.Charged:
                    renderer.material.EnableKeyword("_EMISSION");
<<<<<<< HEAD
                    //_coreSoundState.EventInstance.setParameterByNameWithLabel("PowerCore", "Insert");
                    //_coreSoundState.Play();
=======
                    _coreSoundState.EventInstance.setParameterByNameWithLabel("PowerCore", "Insert");// plays "Insert" parameter sound
                    PlayCoreSound();
>>>>>>> Production
                    break;
            }
            _player.DropItem(true);
            _sockettedCore = core;
            _sockettedCore.LockedInPlace = true;
            _sockettedCore.transform.parent = transform;
            _sockettedCore.transform.position = _socketPosition.position;

            Portal.ActivateMatchingPortals(_requiredCoreColour);

            if (_switchTargets == null || _switchTargets.Length == 0) return;
            for (int x = 0; x < _switchTargets.Length; x++)
            {
                //_switchTargets[x].Switch(this);
                for (int y = 0; y < _switchTargets[x].SwitchTargets.Length; y++)
                {
                    _switchTargets[x].SwitchTargets[y].Switch(this, _switchTargets[x].ValueToPass, true);
                }
            }
        }

        void Awake()
        {
            //_coreSoundState = GetComponent<StudioEventEmitter>();
        }
        private void DropSocketted()
        {
            if (_player.HeldItem != null) return; //Already holding an item, can't pick up the core
            _sockettedCore.LockedInPlace = false;
            _sockettedCore.transform.parent = null;
            _player.PickupItem(_sockettedCore);
            _sockettedCore = null;

            Portal.DeactivateMatchingPortals(_requiredCoreColour);

            if (_switchTargets == null || _switchTargets.Length == 0) return;
            for (int x = 0; x < _switchTargets.Length; x++)
            {
                //_switchTargets[x].Switch(this);
                for (int y = 0; y < _switchTargets[x].SwitchTargets.Length; y++)
                {
                    _switchTargets[x].SwitchTargets[y].Switch(this, _switchTargets[x].ValueToPass, false);
<<<<<<< HEAD
                    //_coreSoundState.Play();
                    //_coreSoundState.EventInstance.setParameterByNameWithLabel("PowerCore", "Eject");
=======

                    PlayCoreSound();
                    _coreSoundState.EventInstance.setParameterByNameWithLabel("PowerCore", "Eject"); // plays "Eject" parameter sound
>>>>>>> Production


                }
            }
        }
<<<<<<< HEAD
=======


        // plays core sound when null check is not met
        void PlayCoreSound()
        {
            if (_coreSoundState == null) { return; }


            _coreSoundState.Play();


        }
>>>>>>> Production
    }
}