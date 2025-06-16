// -----------------------------------------------------------------------------
// File: PlayerData
// Author: Jaedon D
//
//
// Description: Namespace stores info about the player's data (Placeholder script)
//
// 
// Unity Version: [6000.0.37f1 Hopefully this is the version you're on]
// Project: [Lost Realms]
//
//
// -----------------------------------------------------------------------------

using UnityEngine;
using Unity.Mathematics;

namespace GameVariables
{
    public class PlayerData : MonoBehaviour
    {
        static int maxCoins = 100;      // Amount of coins needed for a life (Default: 100)
        static int maxGems = 3;         // Number of gems needed to end level ? (Default: 3)
        [SerializeField] private int coins, gems;        // Number of gems player has
        enum Status { Beam, Shield }
        public int Coins 
        { 
            get { return coins; }
            set { if (value >= maxCoins)
                {
                    int loops = (int)math.floor(value/maxCoins); // depending on how many coins, run multiple times and award extra lives if neces sary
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
                if (value == maxGems)
                {
                    // Can complete level
                    Debug.Log("Good job, level completed!");
                }
            }
        }

        public void PickUpCoin(int value = 1) // Should default to 1 if no value is given
        {
            this.Coins += value;
            Debug.Log($"Picked up {value} coins. Current total is at: {this.Coins}");
        }
        public void PickUpGem(int value = 1)  // Should default to 1 if no value is given
        {
            this.Gems += value;
            Debug.Log($"Picked up {value} gem(s). Current total is at: {this.Gems}");
        }
    }
}

