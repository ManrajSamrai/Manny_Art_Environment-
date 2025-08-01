// -----------------------------------------------------------------------------
// File: Coin Counter
// Author: Joshua Byrne
// Contributors: [Everyone who's made modifications to this script]
//
// - Josh Byrne
//
//
// Created: 01/08/2025
//
// Description: This is the script that Will display the player's coin count in the UI.
// 
// Unity Version: [6000.0.50f1 Hopefully this is the version you're on]
// Project: [Lost Realms]
// 
// Date last modified: [The date the last changes were made to this script, again in DD/MM/YY format]
//  01/08/2025 
//  
//
//
// Last modified by: [If you're the last person to modify this script, put your name here and update the date above.]
//
// - Josh

using TMPro;
using UnityEngine;

public class CoinDisplay : MonoBehaviour
{
    public TextMeshProUGUI coinText; // Reference to the TextMeshProUGUI component for displaying coins
    private Coin_Manager coinManager; // Reference to the Coin_Manager script that manages the player's coins


    //
    //
    //                Start Function               
    //
    //
    // We first find the Coin_Manager in the scene and assign it to the coinManager variable.
    //

    void Start()
    {
        coinManager = FindObjectOfType<Coin_Manager>(); // Find the Coin_Manager in the scene
    }

    //
    //
    //                Update Function               
    //
    //
    // We check if coinManager and coinText are assigned, and if so, we update the text to display the current coin count.
    //

    void Update()
    {
        if (coinManager != null && coinText != null) // Check if coinManager and coinText are assigned
        {
            coinText.text = "Coins: " + coinManager.playerCoins; // Update the text to display the current coin count
        }
    }
}
