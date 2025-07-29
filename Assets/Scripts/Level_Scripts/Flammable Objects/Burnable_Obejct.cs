// -----------------------------------------------------------------------------
// File: [Set_On_Fire]
// Author: [Veronica]
// Contributors: [Veronica]
// Created: [04/06/25]
// Description: [Sets Objects like planks on fire]
// 
// Unity Version: [6000.0.37f1]
// Project: [Lost Realms]
// 
// Date last modified: [18/07/25]
// Last modified by: [Jake Finney]
// Note: Updated to work with the current torch system, due to no longer using Flammable tag.
// -----------------------------------------------------------------------------
using System.Collections;
using UnityEngine;

namespace LostRealms.Level {
    public class Burnable_Obejct : Flammable_Object_Base
    {    
        [SerializeField, Tooltip("Drag in what objects you want to burn and make sure to tag it as Flammable in the Tags")] private GameObject _burnableObjects; 
        [SerializeField, Tooltip("Just a visual cue dont need to touch")] private GameObject[] _lightSources;
        [SerializeField, Range(0,5f)] private float _burnDuration = 2f;

        private float _burnTimer = 0f;
        private bool _isBurning = false;

        private void Update()
        {
            _burnTimer = Time.deltaTime;
        }
        private void OnTriggerEnter(Collider other)
        {            
            Debug.LogWarning("Collided with " + other.gameObject);
            //checks 
            //if (!(other.gameObject.CompareTag("Flammable"))) return;
            if (!other.gameObject.TryGetComponent(out Flammable_Object_Base flamObj)) return;
            if (State != FlammableType.Doused) return;

            //Flammable_Object_Base flamObj = other.gameObject.GetComponent<Flammable_Object_Base>();
            if (flamObj.State != FlammableType.Lit) { return; }
            UpdateState(FlammableType.Burning);
        }

        public override void UpdateState(FlammableType newState)
        {
            State = newState;

            switch (State)
            {
                case FlammableType.Burning:
                    //Light up area
                    _isBurning = true;
                    foreach (GameObject obj in _lightSources)
                    {
                        obj.SetActive(true);                       
                    }
                    StartCoroutine(BurnningTime());
                    break;
            }
        }

        //waitforseconds burning timer
        private IEnumerator BurnningTime() 
        { 
            //burning animation 
            yield return new WaitForSeconds(_burnDuration);
            Destroy(gameObject);
        }

    }
}
