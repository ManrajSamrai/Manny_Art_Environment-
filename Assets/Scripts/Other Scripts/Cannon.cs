// -----------------------------------------------------------------------------
// File: [Cannon]
// Author: [Mikyle Yakub]
// Contributors: [Mikyle Yakub]
// Created: [02/06/25]
// Description: [Pulls player to game object's position and then applies an impulse force on the player using the y axis. Manually activated]
// 
// Unity Version: [6000.0.50f1]
// Project: [Lost Realms]
// 
// Date last modified: [02/07/25]
// Last modified by: [Mikyle Yakub]
//
// -----------------------------------------------------------------------------

using System;
using System.Collections;
using UnityEngine;

public class Cannon : MonoBehaviour
{
    [SerializeField][Tooltip("Amount of force to apply to the player")] int force = 10;
    [SerializeField][Tooltip("How much to offset player from cannon, relative to cannon's position")] Vector3 positionOffset;
    [Header("Player Variables")]
    [SerializeField] [Tooltip("When player is fired, how long to pause their controls for")]int pauseControlsForSeconds;
    GameObject player;
    Rigidbody playerRB;
    Rigidbody_Player_Controller playerScript;
    bool launched = false, loaded = false, playerCol = false;

    Collider collision;


    private void Start()
    {
        foreach (Collider col in gameObject.GetComponents<Collider>())
        {
            if (col.isTrigger == false) collision = col;
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            playerCol = true;
            if (player == null) 
            {
                player = other.gameObject;
                playerRB = player.GetComponent<Rigidbody>();
                playerScript = player.GetComponent<Rigidbody_Player_Controller>();
            }
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            playerCol = false;
        }

        collision.enabled = true;
        launched = false;
    }

    Quaternion rotationDiff;

    Quaternion GenerateNewRotation(int invert, bool YRot)
    {
        return new Quaternion(player.transform.rotation.x + (rotationDiff.x * invert), player.transform.rotation.y + (rotationDiff.y * Convert.ToInt32(YRot)), player.transform.rotation.z + (rotationDiff.z * invert), player.transform.rotation.w + (rotationDiff.w * invert));
    }
    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.E) && playerCol && launched == false || Input.GetKeyDown(KeyCode.E) && loaded)
        {
            //Load up the cannon on first input
            if (!loaded)
            {
                loaded = true;
                StopAllCoroutines();
                playerScript.FreezeControls();
                playerRB.constraints &= ~RigidbodyConstraints.FreezeRotation;
                rotationDiff = new Quaternion(transform.rotation.x - player.transform.rotation.x, transform.rotation.y - player.transform.rotation.y, transform.rotation.z - player.transform.rotation.z, transform.rotation.w - player.transform.rotation.w);
                player.transform.rotation = GenerateNewRotation(1, true);
                playerRB.constraints = RigidbodyConstraints.FreezeAll;
                player.transform.position = transform.position + transform.right * positionOffset.x + transform.up * positionOffset.y + transform.forward * positionOffset.z;
                collision.enabled = false;
                return;
            }

            //Fire the cannon on 2nd input
            playerRB.constraints = RigidbodyConstraints.None;
            StartCoroutine(PauseControls());


            Vector3 forceVector = transform.up * force;

            playerRB.AddForce(forceVector, ForceMode.Impulse);
            //player.transform.rotation = GenerateNewRotation(-1, false);
            
            launched = true;
            loaded = false;
        }
    }

    private IEnumerator PauseControls()
    {
        yield return new WaitForSeconds(pauseControlsForSeconds);
        //player.transform.rotation = GenerateNewRotation(-1, false);
        playerRB.constraints = RigidbodyConstraints.FreezeRotation;
        playerScript.ResumeControls();
    }
}
