// -----------------------------------------------------------------------------
// File: [TrackedCannonBall]
// Author: [Mikyle Yakub]
// Contributors: [Mikyle Yakub]
// Created: [13/07/25]
// Description: [After a cannonball is fired, it becomes a tracked cannon ball]
// 
// Unity Version: [6000.0.50f1]
// Project: [Lost Realms]
// 
// Date last modified: [14/07/25]
// Last modified by: [Mikyle Yakub]
//
// -----------------------------------------------------------------------------

using System;
using UnityEngine;

namespace LostRealms.Level.Cannons
{
    public struct TrackedCannonBallConfig
    {
        public CannonBall BallScript;
        public float BallSpeed;
        public AnimationCurve EaseOutCurve;
        public Vector3 Direction;
        public float SpeedDeletion;
        public float DistanceDeletion;
    }

    public class TrackedCannonBall : IDisposable
    {
        public bool MarkedForDeletion { get; private set; }
        public GameObject BallObject { get; private set; }
        private TrackedCannonBallConfig _config;
        float currentTime;
        Vector3 directionPoint;
        public TrackedCannonBall(TrackedCannonBallConfig config, GameObject ball)
        {
            BallObject = ball;
            _config = config;
            directionPoint = config.Direction * int.MaxValue;
            MarkedForDeletion = false;
        }

        public void Update()
        {
            currentTime += Time.fixedDeltaTime;
            float eval = _config.EaseOutCurve != null ? _config.EaseOutCurve.Evaluate(currentTime) : 1;
            float targetSpeed = _config.BallSpeed * eval * Time.fixedDeltaTime;

            if(BallObject != null)
            {
                BallObject.transform.position = Vector3.MoveTowards(BallObject.transform.position, directionPoint, targetSpeed);
            }
            else
            {
                MarkedForDeletion = true;
                return;
            }

            if (targetSpeed < _config.SpeedDeletion || Vector3.Distance(BallObject.transform.position, _config.Direction) > _config.DistanceDeletion)
            {
                MarkedForDeletion = true;
            }
        }
        public void Dispose()
        {

        }
    }
}
