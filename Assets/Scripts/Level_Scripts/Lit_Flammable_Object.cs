
// -----------------------------------------------------------------------------
// File: [List_Flammable_Object]
// Author: [Jake Finney]
// Contributors: [Jake Finney, Alex Costin] 
// Created: [04/06/2025]
// Description: [Any objects that can be lit/unlit.]
// 
// Unity Version: [6000.0.50f1]
// Project: [Lost Realms]
// 
//
// Date last modified: [06/08/2025]
// Last modified by: [Jake Finney]
//
//  Contribution: [Alex Costin did sfx]
// -----------------------------------------------------------------------------

using FMODUnity;
using LostRealms.Player;
using System;
using UnityEngine;

namespace LostRealms.Level
{
    public class Lit_Flammable_Object : Flammable_Object_Base, IInteractable
    {
        [SerializeField] private GameObject[] _lightSources;
        public Action<FlammableType> OnStateUpdate;
        private InputSystem_Actions _input;

        // sfx
        [SerializeField] StudioEventEmitter _heatSound;

        private void Awake()
        {
            _heatSound = GetComponentInChildren<StudioEventEmitter>();
        }

        void Start() {
            ToggleSounds(State == FlammableType.Lit);
            ToggleSources(State == FlammableType.Lit);
        }

        private void ToggleSources(bool enable)
        {
            for (int x = 0; x < _lightSources.Length; x++)
            {
                _lightSources[x].SetActive(enable);
            }
        }

        public void Interact(Player_item_Handler player)
        {
            if (player.HeldTorch == null) return;
            if (State == FlammableType.Lit && player.HeldTorch.State == FlammableType.Unlit)
            {
                player.HeldTorch.UpdateState(FlammableType.Lit);
            }
            else if (State == FlammableType.Unlit && player.HeldTorch.State == FlammableType.Lit)
            {
                UpdateState(FlammableType.Lit);

            }
        }

        public override void UpdateState(FlammableType newState)
        {
            State = newState;
            OnStateUpdate?.Invoke(newState);
            switch (State)
            {
                case FlammableType.Lit:
                    //Light up area
                    ToggleSounds(true);
                    ToggleSources(true);
                    break;
                case FlammableType.Unlit:
                    //Remove light sources
                    ToggleSounds(false);
                    ToggleSources(false);
                    break;
            }
        }

        private void OnDisable()
        {
            if (_input == null) return;
            _input.Disable();

        }

        private void OnEnable()
        {
            if (_input == null) return;
            _input.Enable();

        }


        // plays flame sound based on null check 
        void ToggleSounds(bool play)
        {
            if (_heatSound == null) { return; }
            try {
                if (play) {
                    _heatSound.Play();
                } else {
                    _heatSound.Stop();
                }
            }catch (Exception e) {
                Debug.LogWarning($"FMOD Error Caught! Exception: {e.Message}");
            }
        }

    }
}