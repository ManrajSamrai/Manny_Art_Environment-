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
// Date last modified: [04/07/25]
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
    [SerializeField][Tooltip("Decides whether to fire the player or fire cannon balls")] bool firePlayer;
    [SerializeField][Tooltip("When player is fired, how long to pause their controls for\n\nHas no effect if 'Fire Player' is false")] int pauseControlsForSeconds;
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

    void FindNewCannonBall()
    {
        try
        {
            player = transform.GetChild(0).gameObject;
        }
        catch
        {
            Debug.Log("No more ammo left for cannon");
            gameObject.GetComponent<Cannon>().enabled = false;
            return;
        }

        playerRB = player.GetComponent<Rigidbody>();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            playerCol = true;
            if (player == null) 
            {
                if (firePlayer)
                {
                    player = other.gameObject;
                    playerRB = player.GetComponent<Rigidbody>();
                    playerScript = player.GetComponent<Rigidbody_Player_Controller>();
                }
                else
                {
                    FindNewCannonBall();
                }
            }
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            playerCol = false;
        }

        if(other.gameObject == player)
        {
            collision.enabled = true;
            launched = false;
            if(!firePlayer) FindNewCannonBall();
        }
    }

    Quaternion rotationDiff;

    Quaternion GenerateNewRotation(int invert, bool YRot, Quaternion rotationDiff)
    {
        return new Quaternion(player.transform.rotation.x + (rotationDiff.x * invert), player.transform.rotation.y + (rotationDiff.y * Convert.ToInt32(YRot)), player.transform.rotation.z + (rotationDiff.z * invert), player.transform.rotation.w + (rotationDiff.w * invert));
    }

    public void FireCannon()
    {
        if (!launched || loaded)
        {
            //Load up the cannon on first input
            if (!loaded)
            {
                loaded = true;
                StopAllCoroutines();
                if (firePlayer) playerScript.FreezeControls();
                else
                {
                    //player.transform.parent = transform;
                }
                playerRB.constraints &= ~RigidbodyConstraints.FreezeRotation;
                rotationDiff = new Quaternion(transform.rotation.x - player.transform.rotation.x, transform.rotation.y - player.transform.rotation.y, transform.rotation.z - player.transform.rotation.z, transform.rotation.w - player.transform.rotation.w);
                player.transform.rotation = GenerateNewRotation(1, true, rotationDiff);
                playerRB.constraints = RigidbodyConstraints.FreezeAll;
                player.transform.position = transform.position + transform.right * positionOffset.x + transform.up * positionOffset.y + transform.forward * positionOffset.z;
                return;
            }

            //Fire the cannon on 2nd input
            collision.enabled = false;
            player.transform.parent = null;
            playerRB.constraints = RigidbodyConstraints.None;


            Vector3 forceVector = transform.up * force;

            playerRB.AddForce(forceVector, ForceMode.Impulse);
            //player.transform.rotation = GenerateNewRotation(-1, false, rotationDiff);

            if (firePlayer) StartCoroutine(PauseControls());
            else player.GetComponent<CannonBall>().Launched = true;
            launched = true;
            loaded = false;
        }
    }

    private IEnumerator PauseControls()
    {
        yield return new WaitForSeconds(pauseControlsForSeconds);
        //player.transform.rotation = GenerateNewRotation(-1, false, rotationDiff);
        playerRB.constraints = RigidbodyConstraints.FreezeRotation;
        playerScript.ResumeControls();
    }
}
