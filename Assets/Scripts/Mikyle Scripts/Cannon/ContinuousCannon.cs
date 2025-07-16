using LostRealms.Player;
using System;
using UnityEngine;

namespace LostRealms.Level.Cannons
{
    public class ContinuousCannon : Cannon
    {
        float timer;
        [Header("Endless Fire Options")]
        [SerializeField] GameObject cannonBall;
        [SerializeField] float interval;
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
                Debug.Log(FireCannon());
                FireCannon();
            }
        }
    }
}

