// -----------------------------------------------------------------------------
// File: DisplayStats
// Author: Jaedon D
// Contributors: N/A
// Created: 09/07/25
// Description: Displays the number of coins and gems the player's currently holding. Acting as a placeholder for now.
// 
// Unity Version: [6000.0.50f1 Hopefully this is the version you're on]
// Project: [Lost Realms]
//
// Date last modified: 09/07
// Last modified by: Jaedon D
//
// -----------------------------------------------------------------------------

using UnityEngine;
using GameVariables;
using TMPro;

public class DisplayStats : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private TMP_Text data;
    public GameObject avatar;
    private PlayerData player;
    void Start()
    {
        data = GetComponent<TextMeshProUGUI>();
        if (avatar == null )
        {
            avatar = GameObject.Find("Current Player");
        }

        player = avatar.GetComponent<PlayerData>();
    }

    // Update is called once per frame
    void Update()
    {
        data.text = $"Number of Fireflies: {player.Gems} / {PlayerData.maxGems} \n Number of Coins: {player.Coins} / {PlayerData.maxCoins} \n Number of Lives: {player.Lives}";
        print( "data" );
    }
}
