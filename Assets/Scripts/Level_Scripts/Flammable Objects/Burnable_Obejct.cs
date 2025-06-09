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
// Date last modified: [04/06/25]
// Last modified by: [Veronica]
//
// -----------------------------------------------------------------------------
using System.Collections;
using UnityEngine;

namespace LostRealms.Level {
    public class Burnable_Obejct : Flammable_Object_Base
    {        
        [SerializeField] private float _radius = 5f;
        [SerializeField] private GameObject _burnableObjects;
        [SerializeField] private GameObject[] _lightSources;

        [SerializeField] private float _burnDuration = 2f;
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
            if (!(other.gameObject.CompareTag("Flammable"))) return;
            if (State != FlammableType.Doused) return;

            Flammable_Object_Base flamObj = other.gameObject.GetComponent<Flammable_Object_Base>();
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
