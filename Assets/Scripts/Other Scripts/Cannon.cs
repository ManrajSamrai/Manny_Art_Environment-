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
// Date last modified: [30/06/25]
// Last modified by: [Mikyle Yakub]
//
// -----------------------------------------------------------------------------

using UnityEngine;

public class Cannon : MonoBehaviour
{
    [SerializeField] int force = 10;
    [SerializeField] Vector3 positionOffset;
    [Header("Player Variables")]
    GameObject player;
    Rigidbody playerRB;
    Rigidbody_Player_Controller playerScript;
    bool launched = false, loaded = false, playerCol = false;

    private void OnTriggerEnter(Collider other)
    {
        Debug.Log("Overlap");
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

        launched = false;
    }

    private void Update()
    {
        Debug.Log(transform.up);
        if (Input.GetKeyDown(KeyCode.E) && playerCol && launched == false || Input.GetKeyDown(KeyCode.E) && loaded)
        {
            if (!loaded)
            {
                loaded = true;
                playerScript.FreezeControls();
                playerRB.constraints = RigidbodyConstraints.FreezeAll;
                player.transform.position = new Vector3(transform.position.x + positionOffset.x, transform.position.y + positionOffset.y, transform.position.z + positionOffset.z);
                return;
            }

            playerRB.constraints = RigidbodyConstraints.FreezeRotation;
            playerScript.ResumeControls();

            playerRB.AddForce(transform.up * force, ForceMode.Impulse);
            launched = true;
            loaded = false;
        }
    }
}
