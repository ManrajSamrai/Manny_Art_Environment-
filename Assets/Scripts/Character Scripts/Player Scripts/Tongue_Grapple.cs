// -----------------------------------------------------------------------------
// File: [Tongue_Grapple]
// Author: [Callum Hadley]
// Contributors: [Callum Hadley]
// Created: [03/06/2025]
// Description: [Give the character the ability to grapple enemies and pull them]
// 
// Unity Version: [6000.0.030f1]
// Project: [Lost Realms]
// Date last modified: 09/06/2025 [The date the last changes were made to this script, again in DD/MM/YY format]
// Last modified by: Callum Hadley [If you're the last person to modify this script, put your name here and update the date above.]
//
// -----------------------------------------------------------------------------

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

    public float grapplePromptDistance = 5f; // Distance at which prompt appears
    public KeyCode grappleKey = KeyCode.Space; // The key to press to grapple
    public GameObject grapplePromptPrefab; // The UI prompt prefab

    private GameObject nearestEnemy;
    private GameObject activePrompt;
    private GameObject attachedEnemy; // Reference to the enemy
    private float tongueTimer;
    private bool tongueExtending;
    private Vector3 tongueTargetPos;

    private void Start()
    {
        tongueLine.positionCount = 2;
        tongueLine.enabled = false;
    }
    void Update()
    {
        FindNearestEnemy();

        if (nearestEnemy != null)
        {
            ShowPrompt(nearestEnemy);

            if (Input.GetKeyDown(grappleKey))
            {
                AttachTongueToEnemy(nearestEnemy);
            }
        }
        else
        {
            HidePrompt();
        }

        //if (Input.GetMouseButtonDown(0)) // Left mouse button (subject to change)
        //{
        //    LaunchTongue();
        //}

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
            else
            {
                // Directly pull while holding right mouse button
                if (Input.GetMouseButton(1) && !tongueExtending) // Right mouse button (subject to change)
                {
                    PullEnemyDirectly();
                }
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
            }
        }
        else
        {
            tongueLine.enabled = false;
        }
    }

    // If the tongue collides with an enemy, show the tongue
    //void LaunchTongue()
    //{
    //    Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
    //    if (Physics.Raycast(ray, out RaycastHit hit, tongueRange))
    //    {
    //        if (hit.collider.CompareTag("Enemy"))
    //        {
    //            attachedEnemy = hit.collider.gameObject;
    //            tongueTargetPos = attachedEnemy.transform.position;
    //            tongueTimer = 0f;
    //            tongueExtending = true;

    //            tongueLine.enabled = true;
    //            tongueLine.SetPosition(0, tongueOrigin.position);
    //            tongueLine.SetPosition(1, tongueOrigin.position);
    //        }
    //    }
    //}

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

    void FindNearestEnemy()
    {
        float minDist = Mathf.Infinity;
        GameObject closet = null;

        GameObject[] enemies = GameObject.FindGameObjectsWithTag("Enemy");

        foreach (var enemy in enemies)
        {
            float dist = Vector3.Distance(transform.position, enemy.transform.position);
            if (dist < grapplePromptDistance && dist < minDist)
            {
                minDist = dist;
                closet = enemy;
            }
        }

        nearestEnemy = closet;
    }

    void ShowPrompt(GameObject enemy)
    {
        if (activePrompt == null)
        {
            activePrompt = Instantiate(grapplePromptPrefab);
        }

        // Position prompt above enemy's head
        Vector3 promptPos = enemy.transform.position + Vector3.up * 2f;
        activePrompt.transform.position = promptPos;

        // Make prompt face the camera
        Camera camera = Camera.main;

        if (camera != null)
        {
            activePrompt.transform.LookAt(activePrompt.transform.position + camera.transform.rotation * Vector3.forward, camera.transform.rotation * Vector3.up);
        }
    }

    void HidePrompt()
    {
        if (activePrompt != null)
        {
            Destroy(activePrompt);
            activePrompt = null;
        }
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
}
