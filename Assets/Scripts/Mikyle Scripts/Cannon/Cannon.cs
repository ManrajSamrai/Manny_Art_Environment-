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
    bool launched = false, loaded = false;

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
            player = null;
            return;
        }

        playerRB = player.GetComponent<Rigidbody>();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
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
        if(other.gameObject == player)
        {
            collision.enabled = true;
            launched = false;
            if(!firePlayer) FindNewCannonBall();
        }
    }

    public bool FireCannon()
    {
        if (player == null) return false;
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
                playerRB.constraints = RigidbodyConstraints.FreezeAll;
                player.transform.rotation = transform.rotation;
                player.transform.position = transform.position + transform.right * positionOffset.x + transform.up * positionOffset.y + transform.forward * positionOffset.z;
                return true;
            }

            //Fire the cannon on 2nd input
            collision.enabled = false;
            player.transform.parent = null;
            playerRB.constraints = RigidbodyConstraints.None;


            Vector3 forceVector = transform.up * force;

            playerRB.AddForce(forceVector, ForceMode.Impulse);
            //player.transform.rotation = new Quaternion(0, player.transform.rotation.y, 0, player.transform.rotation.w);

            if (firePlayer) StartCoroutine(PauseControls());
            else player.GetComponent<CannonBall>().Launched = true;
            launched = true;
            loaded = false;
            return true;
        }
        return false;
    }

    private IEnumerator PauseControls()
    {
        yield return new WaitForSeconds(pauseControlsForSeconds);
        player.transform.rotation = new Quaternion(0, player.transform.rotation.y, 0, player.transform.rotation.w);   //Makes player stand up upon returning control
        playerRB.constraints = RigidbodyConstraints.FreezeRotation;
        playerScript.ResumeControls();
    }
}
