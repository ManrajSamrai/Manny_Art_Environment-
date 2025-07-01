// -----------------------------------------------------------------------------
// File: LightBeamReflection
// Author: Scott Tinsley
// Contributors: Scott Tinsley
//
//
// Created: 24/06/2025
//
// Description: This is my very basic light beam reflection and simply ray trace using a linerender and can be adjusted how many reflections and the distance.
// 
// Unity Version: [6000.0.50f1 Hopefully this is the version you're on]
// Project: [Lost Realms]
// 
// Date last modified: [The date the last changes were made to this script, again in DD/MM/YY format]
//
//  24/06/2025
//  30/06/2025
//  01/07/2025
//
// Last modified by: [If you're the last person to modify this script, put your name here and update the date above.]
//
// - Scott

using System.Collections.Generic;
using UnityEngine;

public class LightBeamReflection : MonoBehaviour
{
    [SerializeField] int maxReflections = 5; //How many times the beam will bounce
    [SerializeField] float maxDistance = 100f; //How far the beam can travel before it stops
    public LineRenderer lineRenderer; //Draws the beam

    private void Start()
    {
        lineRenderer = GetComponent<LineRenderer>(); //Ensures whater the script is on the linerender is on
    }

    private void Update()
    {
        DrawReflectedRay(transform.position, transform.forward, maxReflections);
    }
    void DrawReflectedRay(Vector3 startPosition, Vector3 direction, int reflections)
    {
        Vector3 currentPosition = startPosition;
        Vector3 currentDirection = direction;

        //Creates a list to store hit points in
        var points = new List<Vector3> { currentPosition };

        for (int i = 0; i < reflections; i++)
        {
            if (Physics.Raycast(currentPosition, currentDirection, out RaycastHit hit, maxDistance))
            {
                currentPosition = hit.point;
                points.Add(currentPosition);
                currentDirection = Vector3.Reflect(currentDirection, hit.normal);
            }
            else
            {
                //If the raycast dosent hit anything then it allows to go max distance which is set by variable
                points.Add(currentPosition + currentDirection * maxDistance);
                break;
            }
        }

        lineRenderer.positionCount = points.Count;
        lineRenderer.SetPositions(points.ToArray());
    }

}
