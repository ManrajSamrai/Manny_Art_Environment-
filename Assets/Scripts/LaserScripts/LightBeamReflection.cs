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
//  07/07/2025
//  15/07/2025
//  18/07/2025
//
// Last modified by: [If you're the last person to modify this script, put your name here and update the date above.]
//
// - Scott

using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using static UnityEditor.Experimental.GraphView.GraphView;

public class LightBeamReflection : MonoBehaviour
{
    [SerializeField] int maxReflections = 5; //How many times the beam will bounce
    [SerializeField] float maxDistance = 100f; //How far the beam can travel before it stops
    public LineRenderer lineRenderer; //Draws the beam
    private List<LightBeamTriggerScript> previouslyHit = new List<LightBeamTriggerScript> ();
    Player_Health _player;
    BreakableWall _breakableWall;
    [SerializeField] private bool isLaserActive = true;

    public void SetLaserActive(bool isActive)
    {
        this.enabled = isActive;
        lineRenderer.enabled = isActive;

        if (!isActive )
        {
            foreach (var trig in previouslyHit )
            {
                if (trig != null)
                {
                    trig.SetHitState(false);

                    var childlaser = trig.GetComponent<LightBeamReflection>();

                    if(childlaser != null )
                    {
                        childlaser.SetLaserActive(false);
                    }
                }
            }
            previouslyHit.Clear();
        }

    }
    private void Start()
    {
        lineRenderer = GetComponent<LineRenderer>(); //Ensures whater the script is on the linerender is on
    }

    private void Update()
    {
        if (isLaserActive)
        {
            DrawReflectedRay(transform.position, transform.forward, maxReflections);
        }
        else
        {
            ClearBeamHits();
        }
    }
    void DrawReflectedRay(Vector3 startPosition, Vector3 direction, int reflections)
    {
        foreach (var trig in previouslyHit)
        {
            if (trig != null)
                trig.SetHitState(false);
        }
        previouslyHit.Clear();

        Vector3 currentPosition = startPosition;
        Vector3 currentDirection = direction;
        var points = new List<Vector3> { currentPosition };

        for (int i = 0; i < reflections; i++)
        {
            if (Physics.Raycast(currentPosition, currentDirection, out RaycastHit hit, maxDistance))
            {

                //Debug.Log("Laser is hitting" + hit.collider.name);

                if (hit.collider.gameObject == gameObject) continue;

                currentPosition = hit.point;
                points.Add(currentPosition);

                if (hit.collider.CompareTag("Player"))
                {
                    _player = hit.transform.GetComponent<Player_Health>();
                    _player.PlayerTakeDamage();
                }
                if (hit.collider.CompareTag("BreakableWall"))
                {
                    _breakableWall = hit.transform.GetComponent<BreakableWall>();
                    _breakableWall.WallTakeDamage(5);
                    //DAMAGEPLAYERHERE
                }

                var trigger = hit.collider.GetComponent<LightBeamTriggerScript>();

                if (trigger != null)
                {
                    trigger.SetHitState(true);
                    previouslyHit.Add(trigger);

                    if (trigger.isgoalblock || trigger.iscontinueblock) //If its a control or continue variable the laser will break
                    {
                        var childlaser = trigger.GetComponent<LightBeamReflection>();
                        if (childlaser != null)

                            childlaser.SetLaserActive(true);

                            break;
                    }

                    if (trigger.ismirror)
                    {
                        currentDirection = Vector3.Reflect(currentDirection, hit.normal);
                        continue;
                    }

                    //If its not a mirror stop reflecting
                    break;

                }
                break;

                }
            else
            {
                //No hit then carry on to max distance
                points.Add(currentPosition + currentDirection * maxDistance);
                break;
            }
        }

        lineRenderer.positionCount = points.Count;
        lineRenderer.SetPositions(points.ToArray());


    }

    public void ClearBeamHits() //This is called to get rid of the line render and reset the hit state
    {
        if (previouslyHit.Count == 0)
            return;

        foreach (var trig in previouslyHit)
        {
            if (trig != null)
                trig.SetHitState(false);
        }

        previouslyHit.Clear();

        if (lineRenderer != null)
        {
            lineRenderer.positionCount = 0;
        }
    }


}
