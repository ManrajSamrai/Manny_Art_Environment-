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
    [Header("References")]
    [SerializeField, Tooltip("Origin is where the tongue will appear from")]
    public Transform tongueOrigin;
    [SerializeField, Tooltip("This is the line renderer you created to display the tongue")]
    public LineRenderer tongueLine;

    [Header("Tongue Settings")]
    [SerializeField, Tooltip("How far will the tongue go")]
    public float tongueRange = 20f;
    [SerializeField, Tooltip("How much delay is there until the tongue pulls the object")]
    public float tongueExtendTime = 0.25f;

    [Header("Direct Pull Settings")]
    [SerializeField, Tooltip("How fast pulling the object will be")]
    public float pullSpeed = 50f;

    [Header("Grapple Prompt Settings")]
    [SerializeField, Tooltip("If the player is within the prompt distance, the prompt will show, if not the prompt will not appear")]
    public float grapplePromptDistance = 20f;
    [SerializeField, Tooltip("What key are you pressing to grapple")]
    public KeyCode grappleKey = KeyCode.Space;
    [SerializeField, Tooltip("Assign your canvas here that you have created for GrapplePrompt")]
    public GameObject grapplePromptPrefab;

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
                autoPulling = true;
            }
        } 

        if (attachedObject != null)
        {
            FaceObject();

            UpdateTongueLine();

            if (autoPulling && !tongueExtending)
            {
                AutoPullObject();
            }

            // Detach if enemy is close enough
            if (Vector3.Distance(attachedObject.transform.position, tongueOrigin.position) < 1f)
            {
                attachedObject = null;
                tongueLine.enabled = false;
                autoPulling = false;

                // After detach, check if near enemy and show prompt again
                FindNearbyObjects();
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
            attachedObject = null;
            tongueLine.enabled = false;
            autoPulling = false;
        }
    }
}
