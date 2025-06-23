// -----------------------------------------------------------------------------
// File: [Tongue_Grapple]
// Author: [Callum Hadley]
// Contributors: [Callum Hadley]
// Created: [03/06/2025]
// Description: [Give the character the ability to grapple objects and pull them]
// 
// Unity Version: [6000.0.030f1]
// Project: [Lost Realms]
// Date last modified: 16/06/2025
// Last modified by: Callum Hadley
//
// -----------------------------------------------------------------------------

using NUnit.Framework;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class Tongue_Grapple : MonoBehaviour
{
    [Header("References - Origin is where tongue will appear from")]
    public Transform tongueOrigin; // This is where the tongue launches from
    public LineRenderer tongueLine; // Displays the tongue

    [Header("Tongue Settings")]
    public float tongueRange = 20f; // How far the tongue will go
    public float tongueExtendTime = 0.25f; // How fast the tongue will travel towards the object
    private bool usePhysicsPull = false; // Toggle between physics and direct

    [Header("Direct Pull Settings")]
    public float pullSpeed = 50f; // How fast pulling the object will be

    [Header("Spring Joint Settings (Unsure if works)")]
    public float springForce = 50f;
    public float springDamper = 5f;
    public float springMaxDistance = 2f;

    [Header("Grapple Prompt Settings")]
    public float grapplePromptDistance = 20f; // Distance at which prompt appears
    public KeyCode grappleKey = KeyCode.Space; // The key to press to grapple
    public GameObject grapplePromptPrefab; // The UI prompt prefab

    private List<GameObject> nearbyObjects = new List<GameObject>();
    private int selectedObjectIndex = 0;

    private GameObject nearestObject;
    private GameObject activePrompt;
    private GameObject attachedObject; // Reference to the object
    private float tongueTimer;
    private bool tongueExtending;
    private bool promptVisible = false;
    private bool autoPulling = false;
    private Vector3 tongueTargetPos;
    

    private void Start()
    {
        tongueLine.positionCount = 2;
        tongueLine.enabled = false;
    }
    void Update()
    {
        FindNearbyObjects();

        if (nearbyObjects.Count > 0)
        {
            // Clamp index just in case
            selectedObjectIndex = Mathf.Clamp(selectedObjectIndex, 0, nearbyObjects.Count - 1);

            // Cycle enemies with arrow keys (left/right)
            if (Input.GetKeyDown(KeyCode.E))
            {
                selectedObjectIndex = (selectedObjectIndex + 1) % nearbyObjects.Count;
            }
            else if (Input.GetKeyDown(KeyCode.Q))
            {
                selectedObjectIndex--;
                if (selectedObjectIndex < 0) selectedObjectIndex = nearbyObjects.Count - 1;
            }

            nearestObject = nearbyObjects[selectedObjectIndex];
        }
        else
        {
            nearestObject = null;
            selectedObjectIndex = 0;
        }

        // Show prompt only if not currently attached to enemy
        if (attachedObject == null && nearestObject != null)
        {
            ShowPrompt(nearestObject);

            // On press, attach tongue and hide prompt
            if (Input.GetKeyDown(grappleKey))
            {
                AttachTongueToObject(nearestObject);
                HidePrompt();
            }
        }
        else
        {
            HidePrompt();
        }

        // Animate tongue extension
        if (tongueExtending)
        {
            tongueTimer += Time.deltaTime;
            float t = Mathf.Clamp01(tongueTimer / tongueExtendTime);
            Vector3 currentTongueEnd = Vector3.Lerp(tongueOrigin.position, tongueTargetPos, t);

            tongueLine.SetPosition(0, tongueOrigin.position);
            tongueLine.SetPosition(1, currentTongueEnd); // Extend outward

            if (t >= 1f)
            {
                tongueExtending = false;

                // If physics mode, add SpringJoint
                if (usePhysicsPull && attachedObject)
                {
                    if (!attachedObject.GetComponent<SpringJoint>())
                    {
                        var joint = attachedObject.AddComponent<SpringJoint>();
                        joint.connectedAnchor = tongueOrigin.position;
                        joint.spring = springForce;
                        joint.damper = springDamper;
                        joint.minDistance = 0f;
                        joint.maxDistance = springMaxDistance;
                    }
                }
                else
                {
                    autoPulling = true;
                }
            }
        } 

        if (attachedObject != null)
        {
            FaceObject();

            UpdateTongueLine();

            if (usePhysicsPull)
            {
                // Update SpringJoint anchor as frog moves
                var joint = attachedObject.GetComponent<SpringJoint>();
                if (joint)
                {
                    joint.connectedAnchor = tongueOrigin.position;
                }
            }
            else if(autoPulling && !tongueExtending)
            {
                AutoPullObject();
            }

            // Detach if enemy is close enough
            if (Vector3.Distance(attachedObject.transform.position, tongueOrigin.position) < 1f)
            {
                if (usePhysicsPull)
                {
                    var joint = attachedObject.GetComponent<SpringJoint>();
                    if (joint) Destroy(joint);
                }

                attachedObject = null;
                tongueLine.enabled = false;
                autoPulling = false;

                // After detach, check if near enemy and show prompt again
                FindNearbyObjects(); ;
                if (nearbyObjects.Count > 0)
                {
                    selectedObjectIndex = 0;
                    nearestObject = nearbyObjects[selectedObjectIndex];
                    ShowPrompt(nearestObject);
                }
            }
        }
        else
        {
            tongueLine.enabled = false;
            autoPulling = false;
        }
    }

    private void LateUpdate()
    {
        if (promptVisible && activePrompt != null && nearestObject != null)
        {
            Vector3 promptPos = nearestObject.transform.position + Vector3.up * 2f;
            activePrompt.transform.position = promptPos;

            Camera camera = Camera.main;
            if (camera != null)
            {
                // Make Prompt face camera
                activePrompt.transform.rotation = Quaternion.LookRotation(activePrompt.transform.position - camera.transform.position);
            }

            if (!activePrompt.activeSelf)
                activePrompt.SetActive(true);
        }
        else if (activePrompt != null && activePrompt.activeSelf)
        {
            activePrompt.SetActive(false);
        }
    }

    void UpdateTongueLine()
    {
        tongueLine.SetPosition(0, tongueOrigin.position);
        tongueLine.SetPosition(1, attachedObject.transform.position);
    }

    // If the tongue is attached, pull the object towards the player
    void PullObjectDirectly()
    {
        Vector3 direction = (tongueOrigin.position - attachedObject.transform.position).normalized;
        attachedObject.transform.position += direction * pullSpeed * Time.deltaTime;
    }

    void FaceObject()
    {
        Vector3 directionToObject = attachedObject.transform.position - transform.position;
        directionToObject.y = 0; // Keeps player's rotation only on the horizontal plane
        if (directionToObject != Vector3.zero)
        {
            Quaternion targetRotation = Quaternion.LookRotation(directionToObject); // Creates a rotation looking towards the object
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, 10f * Time.deltaTime); // Smoothly rotates the player from its current rotation to face the object
        }
    }

    void FindNearbyObjects()
    {
        nearbyObjects.Clear();
        GameObject[] objects = GameObject.FindGameObjectsWithTag("Object");
        foreach (var obj in objects)
        {
            float dist = Vector3.Distance(transform.position, obj.transform.position);
            if (dist < grapplePromptDistance)
            {
                nearbyObjects.Add(obj);
            }
        }
    }

    void ShowPrompt(GameObject obj)
    {
        if (activePrompt == null)
        {
            activePrompt = Instantiate(grapplePromptPrefab);
        }

        promptVisible = true;
    }

    void HidePrompt()
    {
        promptVisible = false;
    }

    void AttachTongueToObject(GameObject obj)
    {
        if (attachedObject != null)
        {
            return; // Already attached to one
        }

        attachedObject = obj;
        tongueTargetPos = attachedObject.transform.position;
        tongueTimer = 0f;
        tongueExtending = true;

        tongueLine.enabled = true;
        tongueLine.SetPosition(0, tongueOrigin.position);
        tongueLine.SetPosition(1, tongueOrigin.position);
    }

    void AutoPullObject()
    {
        float step = pullSpeed * Time.deltaTime;
        attachedObject.transform.position = Vector3.MoveTowards(attachedObject.transform.position, tongueOrigin.position, step);
    }

    public void DetachIfAttached(GameObject obj)
    {
        if (attachedObject == obj)
        {
            if (usePhysicsPull)
            {
                var joint = attachedObject.GetComponent<SpringJoint>();
                if (joint) Destroy(joint);
            }

            attachedObject = null;
            tongueLine.enabled = false;
            autoPulling = false;
        }
    }
}
