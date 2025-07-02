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
    [Header("Assignables")]
    [SerializeField, Tooltip("Waypoints are points where the minecart will travel to in order")]
    public Transform[] waypoints;
    public float speed = 5f;
    [SerializeField, Tooltip("Where The player will sit in the minecart")]
    public Transform enterSeat;
    [SerializeField, Tooltip("Where The player needs to stand to enter the minecart")]
    public Collider triggerCollider;
    [SerializeField, Tooltip("Where The player will exit the minecart")]
    public Transform exitPoint;
    [Header("Ignore")]
    public bool isMoving = false;
    public bool hasCompletedRide = false;

    private int _currentWaypointIndex = 0;

    [Header("Obstacle Check")]
    public float raycastHeightOffset = 0.5f;
    public float raycastRadius = 0.5f;
    public LayerMask obstacleLayers = Physics.DefaultRaycastLayers;

    void Update()
    {
        if (!isMoving || hasCompletedRide || waypoints.Length == 0) return;

        Transform target = waypoints[_currentWaypointIndex];
        Vector3 direction = (target.position - transform.position).normalized;
        float distance = Vector3.Distance(transform.position, target.position);

        // Raycast ahead to check for obstacles
        Vector3 rayOrigin = transform.position + Vector3.up * raycastHeightOffset;

        if (Physics.SphereCast(rayOrigin, raycastRadius, direction, out RaycastHit hit, distance, obstacleLayers))
        {
            Debug.Log("Minecart blocked by: " + hit.collider.name);
            EndRideEarly();
            return;
        }

        // Rotate toward target
        Vector3 flatDirection = new Vector3(direction.x, 0f, direction.z);
        if (flatDirection.sqrMagnitude > 0.01f)
        {
            Quaternion targetRotation = Quaternion.LookRotation(flatDirection);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, Time.deltaTime * 5f);
        }

        // Move toward target
        transform.position = Vector3.MoveTowards(transform.position, target.position, speed * Time.deltaTime);

        // Reached waypoint
        if (Vector3.Distance(transform.position, target.position) < 0.1f)
        {
            _currentWaypointIndex++;
            if (_currentWaypointIndex >= waypoints.Length)
            {
                EndRideEarly();
            }
        }
    }

    private void EndRideEarly()
    {
        isMoving = false;
        hasCompletedRide = true;

        if (triggerCollider != null)
            triggerCollider.enabled = false;

        Debug.Log("Minecart ride ended");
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
