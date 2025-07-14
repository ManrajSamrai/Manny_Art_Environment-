// -----------------------------------------------------------------------------
// File: [ContinuousCannon]
// Author: [Mikyle Yakub]
// Contributors: [Mikyle Yakub]
// Created: [13/07/25]
// Description: [Fire cannon balls continuously]
// 
// Unity Version: [6000.0.50f1]
// Project: [Lost Realms]
// 
// Date last modified: [14/07/25]
// Last modified by: [Mikyle Yakub]
//
// -----------------------------------------------------------------------------

using LostRealms.Player;
using System;
using UnityEngine;

namespace LostRealms.Level.Cannons
{
    public class ContinuousCannon : Cannon
    {
        float timer;
        [Header("Endless Fire Options")]
        [SerializeField][Tooltip("Cannonball to shoot")] GameObject cannonBall;
        [SerializeField][Tooltip("Time between each shot")] float interval;
        [SerializeField][Tooltip("Set to -1 for infinite ammo")] int ammo;

        private void Start()
        {
            if (interval <= 0) throw new Exception("Invalid interval specified: " + interval.ToString() + "\nValue must be greater than 0");
            timer = Time.time + interval;
        }

        protected override void FindNewCannonBall()
        {
            if (ammo != 0)
            {
                Instantiate(cannonBall).transform.parent = transform;
                ammo--;
            }
            try
            {

                ball = transform.GetChild(0).gameObject;
                ballScript = ball.GetComponent<CannonBall>();
            }
            catch
            {
                Debug.Log("No more ammo left for cannon");
                ball = null;
                return;
            }
        }

        public override void Interact(Player_item_Handler player)
        {
            Fired = false;
            return;
        }

        private void Update()
        {
            if (Time.time > timer && ammo != 0)
            {
                timer = Time.time + interval;
                FindNewCannonBall();
                FireCannon();
                FireCannon();
            }
        }
    }
}

