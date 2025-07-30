// -----------------------------------------------------------------------------
// File: PlayerData
// Author: Jaedon D
// Contributors: N/A
// Created: 03/06/25
// Description: Namespace stores info about the player's data (Placeholder script)
// 
// Unity Version: [6000.0.37f1 Hopefully this is the version you're on]
// Project: [Lost Realms]
//
// Date last modified: 17/06
// Last modified by: Jaedon D
//
// -----------------------------------------------------------------------------

using UnityEngine;
using Unity.Mathematics;
using System.Collections;


namespace GameVariables
{
    public class PlayerData : MonoBehaviour
    {
        [Tooltip("Number of coins needed to get an extra life")]
        public static int maxCoins = 100;      // Amount of coins needed for a life (Default: 100)

        [Tooltip("Number of Gems required to fully beat the level (Default 3)")]
        public static int maxGems = 3;         // Number of gems needed to end level ? (Default: 3)
        enum Status { Beam, Shield } // If they are needed
        [SerializeField] private int coins, gems, lives;

        [Tooltip("Number of Coins the player has")]
        public int Coins 
        { 
            get { return coins; }
            set {
                coins = value;
                if (value >= maxCoins)
                {
                    int loops = (int)math.floor(value/maxCoins);
                    lives += loops;
                    value -= maxCoins;
                    coins = value;
                }  
            }
        }
        public int Gems
        {
            get { return gems; }
            set
            {
                gems = value;
                if (value >= maxGems)
                {
                    // Can complete level
                    print("Completed!");
                    this.transform.localScale *= 2;
                    gems = maxGems;
                    // Allows the player to go to the next level.
                }
            }
        }
        public int Lives
        {
            get { return lives; }
            set
            {
                lives = value;
                if (lives <= 0)
                {
                    // game over
                }
            }
        }

        public void PickUpCoin(int? value, GameObject obj) // Picks up x amount of coins
        {
            Coin_Script Coin_Script = obj.GetComponent<Coin_Script>();

            this.Coins += value ?? 1;
            Debug.Log($"Picked up {value} coins. Current total is at: {this.Coins}");
            Coin_Script.canBeCollected = false;

            
        }
        public void PickUpGem(int? value, GameObject obj)  // Picks up x amount of gems.
        {
            GemSpinFloat Gem_Script = obj.GetComponent<GemSpinFloat>();

            this.Gems += value ?? 1;
            Debug.Log($"Picked up {value} gem(s). Current total is at: {this.Gems}");
            Gem_Script.canBeCollected = false;
            
        }

        private void Start()
        {
            lives = 5;
        }

        IEnumerator Respawn(GameObject gem) // for coins and gems
        {
            gem.SetActive(false);                    // Hide gem
            yield return new WaitForSeconds(1f);     // Wait x seconds
            gem.SetActive(true);                     // Show gem again
        }

    }
}

