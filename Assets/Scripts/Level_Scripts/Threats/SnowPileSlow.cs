// -----------------------------------------------------------------------------
// File: [SnowPile]
// Author: [Veronica]
// Contributors: [Veronica]
// Created: [02/06/25]
// Description: [Slows player when in the snow pile ]
// 
// Unity Version: [6000.0.37f1]
// Project: [Lost Realms]
// 
// Date last modified: [16/06/23]
// Last modified by: [Veronica]
//
// -----------------------------------------------------------------------------
using UnityEngine;
//NEED TO CHANGE TO REFRENCE THE RIGIDBODY CHARACTER CONTROLLER 
namespace LostRealms.Level.Hazards
{
    public class SnowPileSlow : MonoBehaviour
    {
        Rigidbody_Player_Controller playerMovement;
        private float _originSpeed;
        [SerializeField, Range(0, 1)] float _speedDecrease;


        private void OnTriggerEnter(Collider other)
        {
            if (!other.gameObject.CompareTag("Player")) { return; }
            playerMovement = other.gameObject.GetComponent<Rigidbody_Player_Controller>();
            _originSpeed = playerMovement.MovementSpeed;
            playerMovement.MovementSpeed *= _speedDecrease;
        }

        private void OnTriggerExit(Collider other)
        {
            if (!other.gameObject.CompareTag("Player")) { return; }
            playerMovement = other.gameObject.GetComponent<Rigidbody_Player_Controller>();
           
            playerMovement.MovementSpeed = _originSpeed;
        }
    }
}
