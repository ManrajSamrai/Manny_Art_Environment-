// -----------------------------------------------------------------------------
// File: [Tongue_Grapple]
// Author: [Callum Hadley]
// Contributors: [Callum Hadley]
// Created: [24/06/2025]
// Description: [Enables and disables geysers after a short period of time but can also be constantly turned on]
// 
// Unity Version: [6000.0.030f1]
// Project: [Lost Realms]
// Date last modified: 14/07/2025
// Last modified by: Callum Hadley
//
// -----------------------------------------------------------------------------

using UnityEngine;

public class GeyserSteam : MonoBehaviour
{
    [Header("Steam Settings")]
    [SerializeField, Tooltip("Drag and drop your Particle System here")]
    public GameObject steamParticles;
    [SerializeField, Tooltip("How long will the steam last")]
    public float steamDuration = 3f;
    [SerializeField, Tooltip("How long the steam will be turned off for")]
    public float cooldownDuration = 2f;
    [SerializeField, Tooltip("If turned on, the geyser will constantly be on")]
    public bool alwaysOn = false;

    private float timer = 0f;
    private bool isSteaming = false;
    private bool isBlocked = false;

    private void Start()
    {
        // Start with steam off
        steamParticles.SetActive(alwaysOn); // Turn on if alwaysOn is active
        timer = 0f;
        isSteaming = false;
    }

    private void Update()
    {
        if (isBlocked || alwaysOn) return; // Stop update loop if blocked or always on

        timer += Time.deltaTime;

        if (isSteaming)
        {
            if (timer >= steamDuration)
            {
                StopSteam();
            }
        }
        else
        {
            if (timer >= cooldownDuration)
            {
                StartSteam();
            }
        }
    }

    void StartSteam()
    {
        steamParticles.SetActive (true);
        timer = 0f;
        isSteaming = true;
    }

    void StopSteam()
    {
        steamParticles.SetActive(false);
        timer = 0f;
        isSteaming = false;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Object"))
        {
            isBlocked = true;
            steamParticles.SetActive(false); // Stop steam immediately if it's on
        }

        if (other.CompareTag("Light") || other.CompareTag("Fire"))
        {
            DisableLightAndFire(other.gameObject);
        }

        if (other.CompareTag("Player"))
        {
            // Search for torch
            Transform torch = other.transform.Find("Torch");
            if (torch != null)
            {
                foreach (Transform child in torch)
                {
                    if (child.CompareTag("Light") || child.CompareTag("Fire"))
                    {
                        DisableLightAndFire(child.gameObject);
                    }
                }
            }
        }
    }

    private void DisableLightAndFire(GameObject obj)
    {
        Light lightComp = obj.GetComponent<Light>();
        if (lightComp != null)
        {
            lightComp.enabled = false;
        }

        ParticleSystem ps = obj.GetComponent<ParticleSystem>();
        if (ps != null)
        {
            ps.Stop();
        }

        foreach (Transform child in obj.transform)
        {
            DisableLightAndFire(child.gameObject);
        }
    }


    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Object"))
        {
            isBlocked = false;
            
            if (alwaysOn)
            {
                steamParticles.SetActive(true); // Turn it back on immediately
            }
            else
            {
                timer = 0f; // Reset timer to continue cycle
            }
        }
    }
}
