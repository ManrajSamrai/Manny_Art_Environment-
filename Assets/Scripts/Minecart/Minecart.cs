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
// Date last modified: 04/09/2025
// Last modified by: Alex Costin
//
// Contribution: [Alex Costin did sfx] 
// -----------------------------------------------------------------------------
using FMODUnity;
using UnityEngine;
using UnityEngine.VFX;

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
    private bool _isReturning = false;

    [Header("Obstacle Check")]
    public float raycastHeightOffset = 0.5f;
    public float raycastRadius = 0.5f;
    public LayerMask obstacleLayers = Physics.DefaultRaycastLayers;

    [Header("VFX")]
    [SerializeField] private VisualEffect[] _sparksVFX;

    // SFX
    StudioEventEmitter _trackSound;

    private void Awake()
    {
        _trackSound = GetComponentInChildren<StudioEventEmitter>();
    }

    private void Start() => ToggleSparks();

    void Update()
    {
        if (!isMoving || waypoints.Length == 0) return;

        Transform target = waypoints[_currentWaypointIndex];
        Vector3 direction = (target.position - transform.position).normalized;
        float distance = Vector3.Distance(transform.position, target.position);

        Vector3 rayOrigin = transform.position + Vector3.up * raycastHeightOffset;
        if (Physics.SphereCast(rayOrigin, raycastRadius, direction, out RaycastHit hit, distance, obstacleLayers))
        {
            Debug.Log("Minecart blocked");
            EndRideEarly();
            return;
        }

        if (direction.sqrMagnitude > 0.01f)
        {
            Vector3 lookDirection = _isReturning ? -direction : direction;
            Quaternion targetRotation = Quaternion.LookRotation(lookDirection);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, Time.deltaTime * 5f);
        }

        transform.position = Vector3.MoveTowards(transform.position, target.position, speed * Time.deltaTime);

        if (Vector3.Distance(transform.position, target.position) < 0.1f)
        {
            var waypointComponent = target.GetComponent<MinecartWaypoint>();
            if (!_isReturning && waypointComponent != null && waypointComponent.returnHere)
            {
                _isReturning = true;
                _currentWaypointIndex--;
                return;
            }

            if (_isReturning)
            {
                _currentWaypointIndex--;
                if (_currentWaypointIndex < 0)
                {
                    _currentWaypointIndex = 0;
                    isMoving = false;
                    Debug.Log("Minecart returned to start");
                }
            }
            else
            {
                _currentWaypointIndex++;
                if (_currentWaypointIndex >= waypoints.Length)
                {
                    EndRideEarly();
                }
            }
        }
    }

    private void EndRideEarly()
    {
        isMoving = false;
        PlayTrackSound(1);
        hasCompletedRide = false;
        ToggleSparks();
        if (triggerCollider != null)
            triggerCollider.enabled = true;

        Debug.Log("Ride ended");
    }

    public void StartMoving()
    {
        if (hasCompletedRide) return;
        ToggleSparks(true);
        isMoving = true;
        PlayTrackSound(0);
        _currentWaypointIndex = 0;
        _isReturning = false;
    }

    public void SwapPath(Transform[] newWaypoints)
    {
        if (newWaypoints == null || newWaypoints.Length == 0) return;

        waypoints = newWaypoints;
        _currentWaypointIndex = 0;
        hasCompletedRide = false;
        isMoving = true;
        _isReturning = false;

        if (triggerCollider != null)
            triggerCollider.enabled = true;
    }

    private void ToggleSparks(bool enabled = false)
    {
        if (_sparksVFX == null || _sparksVFX.Length == 0) return;
        for (int x = 0; x < _sparksVFX.Length; x++)
        {
            if (enabled)
            {
                _sparksVFX[x].Play();
            }
            else
            {
                _sparksVFX[x].Stop();
            }
        }

    }

    void PlayTrackSound(float cartStop)
    {
        if (_trackSound == null) { return; }
        _trackSound.Play();
        _trackSound.EventInstance.setParameterByName("Transition", cartStop);

    }
}
