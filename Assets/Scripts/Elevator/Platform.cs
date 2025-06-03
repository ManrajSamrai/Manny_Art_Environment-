// -----------------------------------------------------------------------------
// File: Platform
// Author: Scott Tinsley
// Contributors: Scott Tinsley
//
//
// Created: 03/06/2025
//
// Description: This is a script that is attached to a platform that follows waypoints to be used as a elevator or moving platform. 
// 
// Unity Version: [6000.0.50f1 Hopefully this is the version you're on]
// Project: [Lost Realms]
// 
// Date last modified: [The date the last changes were made to this script, again in DD/MM/YY format]
//  03/06/2025 
//
//
// Last modified by: [If you're the last person to modify this script, put your name here and update the date above.]
//
// - Scott tinsley

using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MovingPlatform : MonoBehaviour
{
    [SerializeField]
    private WaypointPath _waypointPath;

    [SerializeField]
    private float _speed; 

    private int _targetWaypointIndex;

    private Transform _previousWaypoint; 
    private Transform _targetWaypoint; 

    private float _timeToWaypoint;
    private float _elapsedTime;

    void Start()
    {
        TargetNextWaypoint();
    }

    void FixedUpdate()
    {
        _elapsedTime += Time.deltaTime;

        float elapsedPercentage = _elapsedTime / _timeToWaypoint;
        elapsedPercentage = Mathf.SmoothStep(0, 1, elapsedPercentage);
        transform.position = Vector3.Lerp(_previousWaypoint.position, _targetWaypoint.position, elapsedPercentage);
        transform.rotation = Quaternion.Lerp(_previousWaypoint.rotation, _targetWaypoint.rotation, elapsedPercentage);

        if (elapsedPercentage >= 1)
        {
            TargetNextWaypoint();
        }
    }


    private void TargetNextWaypoint() 
    {
        _previousWaypoint = _waypointPath.GetWaypoint(_targetWaypointIndex);
        _targetWaypointIndex = _waypointPath.GetNextWaypointIndex(_targetWaypointIndex);
        _targetWaypoint = _waypointPath.GetWaypoint(_targetWaypointIndex);

        _elapsedTime = 0;

        float distanceToWaypoint = Vector3.Distance(_previousWaypoint.position, _targetWaypoint.position);
        _timeToWaypoint = distanceToWaypoint / _speed;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            other.transform.SetParent(transform, true);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            other.transform.SetParent(null);
        }
    }

}
