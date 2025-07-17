// -----------------------------------------------------------------------------
// File: [Cannon_Base]
// Author: [Mikyle Yakub]
// Contributors: [Mikyle Yakub]
// Created: [02/06/25]
// Description: [Shoots cannon balls out the z axis of the gameobject]
// 
// Unity Version: [6000.0.50f1]
// Project: [Lost Realms]
// 
// Date last modified: [14/07/25]
// Last modified by: [Mikyle Yakub]
//
// -----------------------------------------------------------------------------

using System;
using System.Collections.Generic;
using LostRealms.Player;
using UnityEngine;

namespace LostRealms.Level.Cannons
{
    public abstract class Cannon : MonoBehaviour, IInteractable
    {
        protected GameObject ball;
        protected CannonBall ballScript;
        protected List<TrackedCannonBall> trackedBalls = new();
        bool launched = false, loaded = false;

        [SerializeField][Tooltip("How much to offset player from cannon, relative to cannon's position")] protected Vector3 positionOffset;

        [Header("Cannon Ball Physics")]
        [SerializeField][Tooltip("How fast should cannonballs travel")] protected float speed;
        [SerializeField][Tooltip("Speed at which the ball will be deleted")] protected float speedDeletionThreshold;
        [SerializeField][Tooltip("Distance from the cannon, the ball can travel before it is deleted")] protected float distanceDeletionThreshold;
        [SerializeField][Tooltip("Max amount of tracked cannon balls before they start to be deleted")] protected int maxTrackedCannonBalls;
        [SerializeField][Tooltip("Ease out the speed of cannonballs")] protected bool easeOut;
        [SerializeField][Tooltip("Ease out graph to decide how to reduce the speed of the cannon ball")] protected AnimationCurve easeOutCurve;


        [HideInInspector] public bool Fired { get; protected set; }

        public abstract void Interact(Player_item_Handler player);

        protected void SharedInteract(Player_item_Handler player)
        {
            CannonBall ball;
            if ((ball = player.gameObject.GetComponentInChildren<CannonBall>()) != null && !loaded)
            {
                player.DropItem();
                ball.transform.parent = transform;
                FindNewCannonBall();
                Fired = FireCannon();
            }
            else
            {
                FindNewCannonBall();
                Fired = FireCannon();
            }
        }

        protected int SpawnNewBall(GameObject cannonball, int ammo = 0)
        {
            Instantiate(cannonball).transform.parent = transform;
            return ammo - 1;
        }

        protected virtual void FindNewCannonBall()
        {
            try
            {
                ball = transform.GetChild(0).gameObject;
                ballScript = ball.GetComponent<CannonBall>();
            }
            catch(UnityException)
            {
                Debug.Log("No more ammo left for cannon");
                ball = null;
                return;
            }
        }

        public virtual bool FireCannon()
        {
            if (ball == null) return false;
            //Load up the cannon on first input
            if (!loaded)
            {
                loaded = true;
                ball.layer = 0;
                ballScript.RemoveOutline();
                ball.transform.rotation = transform.rotation;
                ball.transform.position = transform.position + transform.right * positionOffset.x + transform.up * positionOffset.y + transform.forward * positionOffset.z;
                return true;
            }

            //Fire the cannon on 2nd input
            ball.transform.parent = null;

            ballScript.Launched = true;
            TrackedCannonBallConfig config = new()
            {
                EaseOutCurve = easeOutCurve,
                BallSpeed = speed,
                Direction = transform.forward,
                BallScript = ballScript,
                DistanceDeletion = distanceDeletionThreshold,
                SpeedDeletion = speedDeletionThreshold
            };

            if (ballScript.UseCustomProperties)
            {
                config.EaseOutCurve = ballScript.EaseOutCurve;
                config.BallSpeed = ballScript.Speed;
            }

            else config.EaseOutCurve = easeOut ? easeOutCurve : null;

            trackedBalls.Add(new TrackedCannonBall(config, ball));
            loaded = false;
            return true;
        }

        protected virtual void RemoveTrackedBall(int index)
        {
            GameObject ball;
            if ((ball = trackedBalls[index].BallObject) != null) Destroy(ball);
            trackedBalls[index].Dispose();
            trackedBalls.RemoveAt(index);
        }

        private void FixedUpdate()
        {
            for (int i = 0; i < trackedBalls.Count; i++)
            {
                trackedBalls[i].Update();

                if (trackedBalls[i].MarkedForDeletion == true)
                {
                    RemoveTrackedBall(i);
                }

                if (trackedBalls.Count > maxTrackedCannonBalls) RemoveTrackedBall(0);
            }
        }

        private void Start()
        {
            if (maxTrackedCannonBalls < 1) throw new Exception("Invalid max tracked cannon balls specified: " + maxTrackedCannonBalls.ToString() + "\nValue must be greater than 0");
        }
    }
}
