// -----------------------------------------------------------------------------
// File: [Tongue_Grapple]
// Author: [Callum Hadley]
// Contributors: [Callum Hadley]
// Created: [03/06/2025]
// Description: [Give the character the ability to grapple enemies and pull them]
// 
// Unity Version: [6000.0.030f1]
// Project: [Lost Realms]
// Date last modified: 10/06/2025 [The date the last changes were made to this script, again in DD/MM/YY format]
// Last modified by: Callum Hadley [If you're the last person to modify this script, put your name here and update the date above.]
//
// -----------------------------------------------------------------------------

using NUnit.Framework;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class Tongue_Grapple : MonoBehaviour
{
    [Header("References")]
    public Transform tongueOrigin; // This is where the tongue launches from
    public LineRenderer tongueLine; // Displays the tongue

    [Header("Tongue Settings")]
    public float tongueRange = 20f; // How far the tongue will go
    public float tongueExtendTime = 0.15f; // How fast the tongue will travel towards the enemy
    public bool usePhysicsPull = false; // Toggle between physics and direct

    [Header("Direct Pull Settings")]
    public float pullSpeed = 3f; // How fast pulling the enemy will be

    [Header("Spring Joint Settings")]
    public float springForce = 50f;
    public float springDamper = 5f;
    public float springMaxDistance = 2f;

    [Header("Grapple Prompt Settings")]
    public float grapplePromptDistance = 5f; // Distance at which prompt appears
    public KeyCode grappleKey = KeyCode.Space; // The key to press to grapple
    public GameObject grapplePromptPrefab; // The UI prompt prefab

    private List<GameObject> nearbyEnemies = new List<GameObject>();
    private int selectedEnemyIndex = 0;

    private GameObject nearestEnemy;
    private GameObject activePrompt;
    private GameObject attachedEnemy; // Reference to the enemy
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
        FindNearbyEnemies();

        if (nearbyEnemies.Count > 0)
        {
            // Clamp index just in case
            selectedEnemyIndex = Mathf.Clamp(selectedEnemyIndex, 0, nearbyEnemies.Count - 1);

            // Cycle enemies with arrow keys (left/right)
            if (Input.GetKeyDown(KeyCode.E))
            {
                selectedEnemyIndex = (selectedEnemyIndex + 1) % nearbyEnemies.Count;
            }
            else if (Input.GetKeyDown(KeyCode.Q))
            {
                selectedEnemyIndex--;
                if (selectedEnemyIndex < 0) selectedEnemyIndex = nearbyEnemies.Count - 1;
            }

            nearestEnemy = nearbyEnemies[selectedEnemyIndex];
        }
        else
        {
            nearestEnemy = null;
            selectedEnemyIndex = 0;
        }

        // Show prompt only if not currently attached to enemy
        if (attachedEnemy == null && nearestEnemy != null)
        {
            ShowPrompt(nearestEnemy);

            // On press, attach tongue and hide prompt
            if (Input.GetKeyDown(grappleKey))
            {
                AttachTongueToEnemy(nearestEnemy);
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
                if (usePhysicsPull && attachedEnemy)
                {
                    if (!attachedEnemy.GetComponent<SpringJoint>())
                    {
                        var joint = attachedEnemy.AddComponent<SpringJoint>();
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

        if (attachedEnemy != null)
        {
            FaceEnemy();

            UpdateTongueLine();

            if (usePhysicsPull)
            {
                // Update SpringJoint anchor as frog moves
                var joint = attachedEnemy.GetComponent<SpringJoint>();
                if (joint)
                {
                    joint.connectedAnchor = tongueOrigin.position;
                }
            }
            else if(autoPulling && !tongueExtending)
            {
                AutoPullEnemy();
            }

            // Detach if enemy is close enough
            if (Vector3.Distance(attachedEnemy.transform.position, tongueOrigin.position) < 1f)
            {
                if (usePhysicsPull)
                {
                    var joint = attachedEnemy.GetComponent<SpringJoint>();
                    if (joint) Destroy(joint);
                }

                attachedEnemy = null;
                tongueLine.enabled = false;
                autoPulling = false;

                // After detach, check if near enemy and show prompt again
                FindNearbyEnemies(); ;
                if (nearbyEnemies.Count > 0)
                {
                    selectedEnemyIndex = 0;
                    nearestEnemy = nearbyEnemies[selectedEnemyIndex];
                    ShowPrompt(nearestEnemy);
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
        if (promptVisible && activePrompt != null && nearestEnemy != null)
        {
            Vector3 promptPos = nearestEnemy.transform.position + Vector3.up * 2f;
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
        tongueLine.SetPosition(1, attachedEnemy.transform.position);
    }

    // If the tongue is attached, pull the enemy towards the player
    void PullEnemyDirectly()
    {
        Vector3 direction = (tongueOrigin.position - attachedEnemy.transform.position).normalized;
        attachedEnemy.transform.position += direction * pullSpeed * Time.deltaTime;
    }

    void FaceEnemy()
    {
        Vector3 directionToEnemy = attachedEnemy.transform.position - transform.position;
        directionToEnemy.y = 0; // Keeps player's rotation only on the horizontal plane
        if (directionToEnemy != Vector3.zero)
        {
            Quaternion targetRotation = Quaternion.LookRotation(directionToEnemy); // Creates a rotation looking towards the enemy
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, 10f * Time.deltaTime); // Smoothly rotates the player from its current rotation to face the enemy
        }
    }

    void FindNearbyEnemies()
    {
        nearbyEnemies.Clear();
        GameObject[] enemies = GameObject.FindGameObjectsWithTag("Enemy");
        foreach (var enemy in enemies)
        {
            float dist = Vector3.Distance(transform.position, enemy.transform.position);
            if (dist < grapplePromptDistance)
            {
                nearbyEnemies.Add(enemy);
            }
        }
    }

    void ShowPrompt(GameObject enemy)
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

    void AttachTongueToEnemy(GameObject enemy)
    {
        if (attachedEnemy != null)
        {
            return; // Already attached to one
        }

        attachedEnemy = enemy;
        tongueTargetPos = attachedEnemy.transform.position;
        tongueTimer = 0f;
        tongueExtending = true;

        tongueLine.enabled = true;
        tongueLine.SetPosition(0, tongueOrigin.position);
        tongueLine.SetPosition(1, tongueOrigin.position);
    }

    void AutoPullEnemy()
    {
        float step = pullSpeed * Time.deltaTime;
        attachedEnemy.transform.position = Vector3.MoveTowards(attachedEnemy.transform.position, tongueOrigin.position, step);
    }
}
