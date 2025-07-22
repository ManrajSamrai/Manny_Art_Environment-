// -----------------------------------------------------------------------------
// File: PickUp 
// Original Author: Jaedon D  
// Contributors: Nawraa A
// Created: 01/06/25
// Description: This script gives the player coins or gems wehn picked up, uses bits from Nawraa's animationstatecontroller script.
// 
// Unity Version: [6000.0.50f1 Hopefully this is the version you're on]
// Project: [Lost Realms]
// 
// Date last modified: 08/07
// Last modified by: Jaedon D
//
// -----------------------------------------------------------------------------

using GameVariables;
using System.Collections;
using UnityEngine;

public class PickUp : MonoBehaviour
{
    public PlayerData Player; // For updating stats
    public CoinInfo CoinInfo;


    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

    }

    void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) { return; }
        Player = other.gameObject.GetComponent<PlayerData>();
        if (Player == null )
        {
            Player = other.gameObject.AddComponent<PlayerData>();
        }
        if (gameObject.CompareTag("Gem"))
        {
            Player.PickUpGem(1, gameObject);
        }
        else if (gameObject.CompareTag("Coin"))
        {
            Player.PickUpCoin(CoinInfo.value, gameObject);
            if (gameObject.GetComponent<PickUp>().CoinInfo.respawnTime <= 0) { Destroy(gameObject); return; }
        }
        
    }

    
}
