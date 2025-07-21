// -----------------------------------------------------------------------------
// File: [MT_TrackedCannonBall]
// Author: [Mikyle Yakub]
// Contributors: [Mikyle Yakub]
// Created: [21/07/25]
// Description: [This is a multithreaded variant of the tracked cannon ball. It performs much worse and should not be used]
// 
// Unity Version: [6000.0.50f1]
// Project: [Lost Realms]
// 
// Date last modified: [21/07/25]
// Last modified by: [Mikyle Yakub]
//
// -----------------------------------------------------------------------------

using System;
using UnityEngine;
using Unity.Jobs;
using Unity.Collections;
using UnityEngine.UIElements;
using UnityEngine.Rendering;

namespace LostRealms.Level.Cannons
{

    public struct TrackedCannonBallJob : IJobParallelFor
    {
        //In
        public int Index;
        public float Eval;
        public float DeltaTime;
        public Vector3 CurrentPosition;
        public Vector3 TargetPosition;

        public float Speed;
        public Vector3 Direction;
        public float SpeedDeletion;
        public float DistanceDeletion;

        //Out
        public NativeArray<Vector3> NewPosition;
        public NativeArray<bool> Delete;

        public void Execute(int index)
        {
            float targetSpeed = Speed * Eval * DeltaTime;

            NewPosition[index] = Vector3.MoveTowards(CurrentPosition, TargetPosition, targetSpeed);

            if (targetSpeed < SpeedDeletion || Vector3.Distance(NewPosition[index], Direction) > DistanceDeletion)
            {
                Delete[index] = true;
                return;
            }

            Delete[index] = false;
        }
    }

    public class MT_TrackedCannonBall : IDisposable
    {
        public bool MarkedForDeletion { get; private set; }
        public GameObject BallObject { get; private set; }
        private TrackedCannonBallConfig _config;
        float currentTime;
        Vector3 directionPoint;
        int _maxTrackedBalls;
        public MT_TrackedCannonBall(TrackedCannonBallConfig config, GameObject ball, int maxTrackedBalls)
        {
            BallObject = ball;
            _config = config;
            _maxTrackedBalls = maxTrackedBalls;
            directionPoint = config.Direction * int.MaxValue;
            MarkedForDeletion = false;
        }

        NativeArray<Vector3> NewPosition;
        NativeArray<bool> Delete;
        JobHandle _trackedBallHandle;
        JobHandle _previousTrackedBallHandle;
        public void Update(int index)
        {
            if (MarkedForDeletion) return;
            if (NewPosition == null || NewPosition.Length != _maxTrackedBalls)
            {
                NewPosition = new NativeArray<Vector3>(_maxTrackedBalls, Allocator.Persistent);
                Delete = new NativeArray<bool>(_maxTrackedBalls, Allocator.Persistent);
            }

            currentTime += Time.fixedDeltaTime;
            float eval = _config.EaseOutCurve != null ? _config.EaseOutCurve.Evaluate(currentTime) : 1;
            //float targetSpeed = _config.BallSpeed * eval * Time.fixedDeltaTime;

            if(BallObject != null)
            {
                TrackedCannonBallJob job = new TrackedCannonBallJob
                {
                    DeltaTime = Time.fixedDeltaTime,
                    CurrentPosition = BallObject.transform.position,
                    TargetPosition = directionPoint,
                    Eval = eval,

                    Speed = _config.BallSpeed,
                    Direction = _config.Direction,
                    SpeedDeletion = _config.SpeedDeletion,
                    DistanceDeletion = _config.DistanceDeletion,

                    NewPosition = NewPosition,
                    Delete = Delete
                };

                _trackedBallHandle = job.ScheduleByRef(_maxTrackedBalls, 1, _previousTrackedBallHandle);
                _previousTrackedBallHandle = _trackedBallHandle;
            }
            else
            {
                MarkedForDeletion = true;
                return;
            }
        }

        public void LateUpdate(int index)
        {
            _trackedBallHandle.Complete();
            try
            {
                if ((MarkedForDeletion = Delete[index]) == true)
                {
                    Dispose();
                    return;
                }
            }
            catch
            {
                Dispose();
                return;
            }
            try
            {
                BallObject.transform.position = NewPosition[index];
            }
            catch { }
        }

        public void Dispose()
        {
            _trackedBallHandle.Complete();
            Delete.Dispose();
            NewPosition.Dispose();
        }
    }
}
