// -----------------------------------------------------------------------------
// File: WApypointPath
// Author: Scott Tinsley
// Contributors: Scott Tinsley
//
//
// Created: 03/06/2025
//
// Description: This script is a script that sets waypoints for a platform to follow it checks how many waypoints their are and in what order.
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

//This requires the platform script and should be attacked to a child of that platform. Yiu can make as many waypoints as you want and move in any direction.

public class WaypointPath : MonoBehaviour
{
    public Transform GetWaypoint(int waypointIndex)
    {
        return transform.GetChild(waypointIndex);
    }

    public int GetNextWaypointIndex(int currentWaypointIndex)
    {
        int nextWaypointIndex = currentWaypointIndex + 1;

        if (nextWaypointIndex == transform.childCount)
        {
            nextWaypointIndex = 0;
        }

        return nextWaypointIndex;
    }
}