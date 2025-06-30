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

    Collider collision;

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

        if(collision == null)
        {
            foreach (Collider col in gameObject.GetComponents<Collider>())
            {
                if (col.isTrigger == false) collision = col;
            }
        }

        collision.enabled = true;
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
                playerRB.constraints &= ~RigidbodyConstraints.FreezeRotation;
                Quaternion rotationDiff = new Quaternion(transform.rotation.x - player.transform.rotation.x, transform.rotation.y - player.transform.rotation.y, transform.rotation.z - player.transform.rotation.z, transform.rotation.w - player.transform.rotation.w);
                player.transform.rotation = new Quaternion(player.transform.rotation.x + rotationDiff.x, player.transform.rotation.y + rotationDiff.y, player.transform.rotation.z + rotationDiff.z, player.transform.rotation.w + rotationDiff.w);
                playerRB.constraints = RigidbodyConstraints.FreezeAll;
                player.transform.SetParent(transform);
                player.transform.localPosition = new Vector3(transform.localPosition.x + positionOffset.x, transform.localPosition.y + positionOffset.y, transform.localPosition.z + positionOffset.z);
                collision.enabled = false;
                return;
            }

            player.transform.SetParent(null);
            playerRB.constraints = RigidbodyConstraints.FreezeRotation;
            playerScript.ResumeControls();

            playerRB.AddRelativeForce(new Vector3(0, force, 0), ForceMode.Impulse);
            launched = true;
            loaded = false;
        }
    }
}
