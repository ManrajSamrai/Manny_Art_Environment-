    using UnityEngine;
using Unity.Mathematics;

namespace GameVariables
{
    public class PlayerData : MonoBehaviour
    {
        static int maxCoins = 100;
        static int maxGems = 3; // change if needed
        private int coins, gems;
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
                if (value == maxGems)
                {
                    // Can complete level
                }
            }
        }

        public void PickUpCoin(int value)
        {
            this.Coins += value;
            print($"Picked up {value} coins. Current total is at: {this.Coins}");
        }
        public void PickUpGem(int value = 1)
        {
            this.Gems += value; //  should default to 1
        }
    }
}

