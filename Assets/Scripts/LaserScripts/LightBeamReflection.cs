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
//  21/07/2025
//  23/07/2025
//  28/07/2025
//
// Last modified by: [If you're the last person to modify this script, put your name here and update the date above.]
//
// - Jake Finney (Note: Just made it set isLaserActive to the value passed in SetLaserActive method)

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
    private bool isSettingLaserNow;
    [SerializeField] private bool isLaserActive = true; //Is the laser on or off

    public void SetLaserActive(bool isActive) //Turns the lasers on and off and resets the triggers if its turning off
    {

        if(isSettingLaserNow) //Prevent a infinite loop of turning on and off
        {
            return;
        }

        isSettingLaserNow = true; //Says that it is currently setting a lsaser

        this.enabled = isActive;
        lineRenderer.enabled = isActive;
        isLaserActive = isActive;

        if (!isActive )
        {
            foreach (var trig in previouslyHit ) //Resets the triggers
            {
                if (trig != null)
                {
                    trig.SetHitState(false); 

                    var childlaser = trig.GetComponent<LightBeamReflection>(); //Turns off any continue blocks or related lasers

                    if(childlaser != null )
                    {
                        childlaser.SetLaserActive(false);
                    }
                }
            }
            previouslyHit.Clear();
        }
        isSettingLaserNow = false; //Finished setting the laser stopping it from trying to do it again
    }
    private void Start()
    {
        lineRenderer = GetComponent<LineRenderer>(); //Ensures whater the script is on the linerender is on
    }

    private void Update()
    {
        if (isLaserActive && !lineRenderer.enabled) //A safty check to ensure that the linerender is visable if the script is acrive
        {
            lineRenderer.enabled = true;
        }

        if (isLaserActive)
        {
            DrawReflectedRay(transform.position, transform.forward, maxReflections); //Draw the laser each frame
        }
        else
        {
            ClearBeamHits(); //Or dont draw it 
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

        Vector3 beamposition = startPosition;
        Vector3 beamdirection = direction;
        var laserpoints = new List<Vector3> { beamposition };

        for (int i = 0; i < reflections; i++)
        {
            if (Physics.Raycast(beamposition, beamdirection, out RaycastHit hit, maxDistance))
            {

                //Debug.Log("Laser is hitting" + hit.collider.name);

                if (hit.collider.gameObject == gameObject) continue;

                beamposition = hit.point;
                laserpoints.Add(beamposition);

                if (hit.collider.CompareTag("Player")) //If it hit the player
                {
                    _player = hit.transform.GetComponent<Player_Health>(); //Get health from player
                    _player.PlayerTakeDamage(); //Damage them
                }
                if (hit.collider.CompareTag("BreakableWall")) //If it hits the breakable wall
                {
                    _breakableWall = hit.transform.GetComponent<BreakableWall>(); //Gets the breakable wall
                    _breakableWall.WallTakeDamage(5); //Damage the wall
                    //DAMAGEPLAYERHERE
                }

                var trigger = hit.collider.GetComponent<LightBeamTriggerScript>();

                if (trigger != null)
                {
                    trigger.SetHitState(true);
                    previouslyHit.Add(trigger);

                    if (trigger.ishitgoalblock || trigger.iscontinueblock) //If its a control or continue variable the laser will break
                    {
                        var childlaser = trigger.GetComponent<LightBeamReflection>();
                        if (childlaser != null)

                            childlaser.SetLaserActive(true);

                            break;
                    }

                    if (trigger.ismirror) //If its a mirror block
                    {
                        beamdirection = Vector3.Reflect(beamdirection, hit.normal);
                        continue; //COntinue reflecting 
                    }

                    //If its not a mirror stop reflecting
                    break; //Not a mirror block stop reflecting

                }
                break;

                }
            else
            {
                //No hit then carry on to max distance
                laserpoints.Add(beamposition + beamdirection * maxDistance); //If it hits nothing it checks max distance variable
                break;
            }
        }

        lineRenderer.positionCount = laserpoints.Count; //Draw lasers line
        lineRenderer.SetPositions(laserpoints.ToArray());


    }

    public void ClearBeamHits() //This is called to get rid of the line render and reset the hit state
    {
        if (previouslyHit.Count == 0) //Resets all hit triggers
            return;

        foreach (var trig in previouslyHit)
        {
            if (trig != null)
                trig.SetHitState(false);
        }

        previouslyHit.Clear();

        if (lineRenderer != null) //Turn off linerender
        {
            lineRenderer.positionCount = 0;
        }
    }


}
