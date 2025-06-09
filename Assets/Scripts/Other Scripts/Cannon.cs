// -----------------------------------------------------------------------------
// File: [Cannon]
// Author: [Mikyle Yakub]
// Contributors: [Mikyle Yakub]
// Created: [02/06/25]
// Description: [Pulls player to game object's position and then applies an impulse force on the player using the y axis. Manually activated]
// 
// Unity Version: [6000.0.30f1]
// Project: [Lost Realms]
// 
// Date last modified: [02/06/25]
// Last modified by: [Mikyle Yakub]
//
// -----------------------------------------------------------------------------

using UnityEngine;

public class Cannon : MonoBehaviour
{
    [SerializeField] int force = 10;
    [SerializeField] float positionOffset = 1.8f;
    [Header("Player Variables")]
    GameObject player;
    bool playerCol = false;

    private void OnTriggerEnter(Collider other)
    {
        Debug.Log("Overlap");
        if (other.gameObject.CompareTag("Player"))
        {
            playerCol = true;
            if(player == null) player = other.gameObject;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            playerCol = false;
        }
    }

    void OnActivate()
    {
        if (playerCol == true)
        {
            player.transform.position = new Vector3(transform.position.x, transform.position.y + positionOffset, transform.position.z);
            player.GetComponent<Rigidbody>().AddForce(force * transform.up, ForceMode.Impulse);
        }
    }
}
