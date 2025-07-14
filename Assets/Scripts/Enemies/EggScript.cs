// -----------------------------------------------------------------------------
// File: EggScript
// Author: Joshua Byrne
// Contributors: [Everyone who's made modifications to this script]
//
// - Josh Byrne
//
//
// Created: 10/06/2025
//
// Description: This is a script that spawns other enemys in out of eggs when the player is in the radius for too long.
// 
// Unity Version: [6000.0.50f1 Hopefully this is the version you're on]
// Project: [Lost Realms]
// 
// Date last modified: [The date the last changes were made to this script, again in DD/MM/YY format]
//  10/06/2025 
// 
//
//
// Last modified by: [If you're the last person to modify this script, put your name here and update the date above.]
//
// - Josh

using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI; // Ensure you have the UI namespace for Text
using TMPro; // Ensure you have the TextMeshPro namespace for TextMeshProUGUI

public class EggScript : MonoBehaviour
{
    [Header("Detection Settings")]
    [Range(0f, 10f)] public float detectionRadius = 3f;
    public float eggTriggerTime = 3f;

    private float proximityTimer = 0f;
    private bool isVibrating = false;

    private List<VibrateScript> eggScripts = new List<VibrateScript>();
    private Transform playerTransform;

    private Vector3 eggPos; // Position of the egg when triggered

    [Header("Enemy Prefab")]
    [SerializeField] GameObject enemytoSpawn; // Prefab to spawn when eggs are triggered

    [Header("Timer Text")]
    public TextMeshPro countdownText; // Reference to the TextMeshProUGUI component for displaying the countdown

    void Start()
    {
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
        {
            playerTransform = playerObj.transform;
        }

        // Cache VibrateScripts from all child objects tagged as "Egg"
        foreach (Transform child in transform)
        {
            if (child.gameObject.layer == LayerMask.NameToLayer("Egg"))
            {
                VibrateScript vibrate = child.GetComponent<VibrateScript>();
                if (vibrate != null)
                {
                    eggScripts.Add(vibrate);
                    vibrate.enabled = false; // Ensure all are off initially
                }
            }
        }

        if (countdownText == null)
        {
            Debug.LogError("Countdown Text is not assigned in the EggScript.");
        }
        else
        {
            countdownText.text = ""; // Clear the countdown text initially
        }

    }

    private void OnValidate()
    {
        if (enemytoSpawn == null)
        {
            Debug.Log("Eggscript - Enemy to spawn is not assigned"); //Lets the developers know if this variable is not assigned
        }
    }

    void FixedUpdate()
    {
        if (playerTransform == null) return;

        // Use OverlapSphere to detect player
        Collider[] hits = Physics.OverlapSphere(transform.position, detectionRadius);
        bool playerInside = false;

        foreach (var hit in hits)
        {
            if (hit.CompareTag("Player"))
            {
                playerInside = true;
                break;
            }
        }

        if (playerInside)
        {
            proximityTimer += Time.fixedDeltaTime;

            if (!isVibrating)
            {
                foreach (var vibrate in eggScripts)
                {
                    vibrate.StoreOriginalPosition();
                    vibrate.enabled = true;
                }
                isVibrating = true;
                Debug.Log("Eggs are now vibrating due to proximity to player.");
            }

            float timeLeft = Mathf.Max(0, eggTriggerTime - proximityTimer);
            if(countdownText != null)
            {
                countdownText.text = $"{timeLeft:F1}"; // Update countdown text
            }

            if (proximityTimer >= eggTriggerTime)
            {
                Debug.Log("Eggs have spawned!");
                // Optional: stop vibrating after spawn
                foreach (var vibrate in eggScripts)
                {

                    eggPos = vibrate.transform.position;

                    Destroy(vibrate.gameObject); // Destroy the VibrateScript GameObject

                    Instantiate(enemytoSpawn, eggPos, Quaternion.identity);
                }

                Destroy(countdownText.gameObject); // Destroy the countdown text object after spawning enemies

                isVibrating = false;
                proximityTimer = 0f;
            }
        }
        else
        {
            // Reset timer and stop vibrating
            if (isVibrating)
            {
                foreach (var vibrate in eggScripts)
                {
                    vibrate.ResetPosition();
                    vibrate.enabled = false;
                }
                isVibrating = false;
                Debug.Log("Player left, vibration stopped.");
            }

            if (countdownText != null)
                countdownText.text = "";

            proximityTimer = 0f;
        }
    }

    

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, detectionRadius);
    }
}
