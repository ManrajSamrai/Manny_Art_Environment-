
// -----------------------------------------------------------------------------
// File: [List_Flammable_Object]
// Author: [Jake Finney]
<<<<<<< HEAD
// Contributors: [Jake Finney]
=======
// Contributors: [Jake Finney, Alex Costin] 
>>>>>>> Production
// Created: [04/06/2025]
// Description: [Any objects that can be lit/unlit.]
// 
// Unity Version: [6000.0.50f1]
// Project: [Lost Realms]
// 
<<<<<<< HEAD
// Date last modified: [18/07/2025]
// Last modified by: [Jake Finney]
=======
//
// Date last modified: [25/07/2025]
// Last modified by: [Alex Costin]
>>>>>>> Production
//
// -----------------------------------------------------------------------------
<<<<<<< HEAD
=======

using FMODUnity;
>>>>>>> Production
using LostRealms.Player;
using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace LostRealms.Level
{
    public class Lit_Flammable_Object : Flammable_Object_Base, IInteractable
    {
        [SerializeField] private GameObject[] _lightSources;
        public Action<FlammableType> OnStateUpdate;
        private InputSystem_Actions _input;

        #region old flammable code
        //private void Start() {
        //    if (transform.parent == null || !transform.parent.CompareTag("Player")) return;
        //    _input = new InputSystem_Actions();
        //    _input.Enable();
        //    _input.Player.Interact.started += OnInteract;
        //}

        //private void OnInteract(InputAction.CallbackContext context) {
        //    Collider[] caught = Physics.OverlapSphere(transform.position, _litCheckRadius);
        //    if (caught.Length < 1) return;
        //    if (State == FlammableType.Unlit) {
        //        foreach (Collider coll in caught) {
        //            if (!coll.gameObject.CompareTag("Flammable")) continue;
        //            if (coll.gameObject == gameObject) continue;
        //            Flammable_Object_Base flamObj = coll.gameObject.GetComponentInParent<Flammable_Object_Base>();
        //            if (flamObj.State != FlammableType.Lit) continue;
        //            UpdateState(FlammableType.Lit);
        //            break;
        //        }
        //    } else if (State == FlammableType.Lit) {
        //        foreach (Collider coll in caught) {
        //            if (!coll.gameObject.CompareTag("Flammable")) continue;
        //            if (coll.gameObject == gameObject) continue;
        //            Flammable_Object_Base flamObj = coll.gameObject.GetComponentInParent<Flammable_Object_Base>();
        //            if (flamObj.State != FlammableType.Unlit) continue;
        //            flamObj.UpdateState(FlammableType.Lit);
        //            break;
        //        }
        //    }
        //}
        #endregion
<<<<<<< HEAD
        
        
        public void Interact(Player_item_Handler player) {
=======

        // sfx
        [SerializeField] StudioEventEmitter _heatSound;

        private void Awake()
        {
            _heatSound = GetComponentInChildren<StudioEventEmitter>();
        }

        void Start() { PlayHeatSound(); }

        public void Interact(Player_item_Handler player)
        {
>>>>>>> Production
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
<<<<<<< HEAD
                    foreach(GameObject obj in _lightSources) {
=======
                    PlayHeatSound();
                    foreach (GameObject obj in _lightSources)
                    {
>>>>>>> Production
                        obj.SetActive(true);
                    }
                    break;
                case FlammableType.Unlit:
                    //Remove light sources
<<<<<<< HEAD
                    foreach(GameObject obj in _lightSources) {
=======
                    _heatSound.Stop();
                    foreach (GameObject obj in _lightSources)
                    {
>>>>>>> Production
                        obj.SetActive(false);
                    }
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
<<<<<<< HEAD
=======

        }


        // plays flame sound based on null check 
        void PlayHeatSound()
        {
            if (_heatSound == null) { return; }
            _heatSound.Play();

>>>>>>> Production
        }

    }
}