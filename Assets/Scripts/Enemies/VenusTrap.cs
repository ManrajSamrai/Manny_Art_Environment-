// -----------------------------------------------------------------------------
// File: VenusTrap
// Author: Joshua Byrne
// Contributors: [Everyone who's made modifications to this script]
//
// - Josh Byrne
//
//
// Created: 09/06/2025
//
// Description: This is a venus fly trap script that closes after a few seconds of the player standing on it and can kill or disable to players movement temporarily.
// 
// Unity Version: [6000.0.50f1 Hopefully this is the version you're on]
// Project: [Lost Realms]
// 
// Date last modified: [The date the last changes were made to this script, again in DD/MM/YY format]
//  09/06/2025 
// 
//
//
// Last modified by: [If you're the last person to modify this script, put your name here and update the date above.]
//
// - Josh



using System.Collections;
using UnityEngine;

public class VenusTrap : MonoBehaviour
{
    [Header("Venus Settings")]
    [Range(0f, 5f)] public float detectionRadius;
    public bool CanTrigger = true;
    private bool TrapTriggered = false;

    [Header("Page Settings")]
    public GameObject leftPage;
    public GameObject rightPage;

    private VibrateScript leftVibrate;
    private VibrateScript rightVibrate;
    private VenusJaw leftJaw;
    private VenusJaw rightJaw;

    [Header("Timing Settings")]

    [Range(0f, 10f)] public int WarningSpeed;
    [Range(0f, 10f)] public int AttackDelay;
    [Range(0f, 10f)] public int PlayerHold;
    [Range(0f, 10f)] public int ResetTime;

    private Rigidbody_Player_Controller player;

    void Start()
    {
        // Cache references
        if (leftPage != null)
        {
            leftVibrate = leftPage.GetComponent<VibrateScript>();
            leftJaw = leftPage.GetComponent<VenusJaw>();
            if (leftVibrate != null)
            {
                leftVibrate.StoreOriginalPosition();
                leftVibrate.enabled = false;
            }
        }

        if (rightPage != null)
        {
            rightVibrate = rightPage.GetComponent<VibrateScript>();
            rightJaw = rightPage.GetComponent<VenusJaw>();
            if (rightVibrate != null)
            {
                rightVibrate.StoreOriginalPosition();
                rightVibrate.enabled = false;
            }
        }
    }

    void FixedUpdate()
    {
        bool playerDetected = false;



        Collider[] hits = Physics.OverlapSphere(transform.position, detectionRadius);
        foreach (Collider hit in hits)
        {
            if (hit.CompareTag("Player"))
            {
                playerDetected = true;

                player = hit.gameObject.GetComponent<Rigidbody_Player_Controller>();
                



                break;
            }
        }

        if (playerDetected && !TrapTriggered)
        {
            TrapTriggered = true;
            StartCoroutine(TriggerTrap());
        }
    }

    IEnumerator TriggerTrap()
    {
        yield return new WaitForSeconds(WarningSpeed); //WarningSpeed

        if (leftVibrate != null) leftVibrate.enabled = true;
        if (rightVibrate != null) rightVibrate.enabled = true;

        Debug.Log("Is Vibrating");

        yield return new WaitForSeconds(AttackDelay); //AttackDelay

        if (leftVibrate != null)
        {
            leftVibrate.enabled = false;
        }
        if (rightVibrate != null)
        {
            rightVibrate.enabled = false;
        }

        Debug.Log("Is Closing");

        if (leftJaw != null)
        {
            leftJaw.isClosing = true;
            leftJaw.isOpening = false;
            player.enabled = false;
            player.GetComponent<Rigidbody>().isKinematic = true;
        }

        if (rightJaw != null)
        {
            rightJaw.isClosing = true;
            rightJaw.isOpening = false;
        }


        yield return new WaitForSeconds(PlayerHold); //PlayerHold


        Debug.Log("Is Opening");

        if (leftJaw != null)
        {
            leftJaw.isOpening = true;
            leftJaw.isClosing = false;
        }

        if (rightJaw != null)
        {
            rightJaw.isOpening = true;
            rightJaw.isClosing = false;
        }

        player.enabled = true;
        player.GetComponent<Rigidbody>().isKinematic = false;

        yield return new WaitForSeconds(1f);

        if (leftVibrate != null) leftVibrate.ResetPosition();
        if (rightVibrate != null) rightVibrate.ResetPosition();

        yield return new WaitForSeconds(ResetTime); //ResetTime

        TrapTriggered = false;

        Debug.Log("Shit happened!");
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, detectionRadius);
    }
}
