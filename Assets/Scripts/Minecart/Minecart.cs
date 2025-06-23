// -----------------------------------------------------------------------------
// File: Minecart
// Author: Szymon N
// Contributors:
// Created: 17/06/2025
// Description: Minecart movement and logic
// 
// Unity Version: 6000.0.50f1
// Project: [Lost Realms]
// 
// Date last modified: 23/06/2025
// Last modified by: Szymon N
//
// -----------------------------------------------------------------------------
using UnityEngine;

public class Minecart : MonoBehaviour
{
    public Transform[] waypoints;
    public float speed = 5f;
    public Transform enterSeat;
    public Collider triggerCollider;
    public bool isMoving = false;
    public Transform exitPoint;
    public bool hasCompletedRide = false;

    private int _currentWaypointIndex = 0;

    void Update()
    {

        if (!isMoving || hasCompletedRide || waypoints.Length == 0) return;

        Transform target = waypoints[_currentWaypointIndex];

        Vector3 fullDirection = target.position - transform.position;

        Vector3 flatDirection = new Vector3(fullDirection.x, 0f, fullDirection.z);

        if (flatDirection.sqrMagnitude > 0.01f)
        {
            Quaternion targetRotation = Quaternion.LookRotation(flatDirection.normalized);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, Time.deltaTime * 5f);
        }

        transform.position = Vector3.MoveTowards(transform.position, target.position, speed * Time.deltaTime);

        // checks to go to next waypoint
        if (Vector3.Distance(transform.position, target.position) < 0.1f)
        {
            _currentWaypointIndex++;
            if (_currentWaypointIndex >= waypoints.Length)
            {
                isMoving = false;
                hasCompletedRide = true;

                if (triggerCollider != null)
                    triggerCollider.enabled = false;
            }
        }
    }

    public void StartMoving()
    {
        if (hasCompletedRide) return;

        isMoving = true;
        _currentWaypointIndex = 0;
    }
    public void SwapPath(Transform[] newWaypoints)
    {
        if (newWaypoints == null || newWaypoints.Length == 0) return;

        waypoints = newWaypoints;
        _currentWaypointIndex = 0;
        hasCompletedRide = false;
        isMoving = true;

        if (triggerCollider != null)
            triggerCollider.enabled = true;
    }

}