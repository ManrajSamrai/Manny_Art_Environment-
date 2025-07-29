// -----------------------------------------------------------------------------
// File: [Game_Data]
// Author: [Jake Finney]
// Contributors: [Jake Finney]
// Created: [17/07/2025]
// Description: [Class that holds all the values for the current game session to be saved.]
// 
// Unity Version: [6000.0.50f1]
// Project: [Lost Realms]
// 
// Date last modified: [18/07/2025]
// Last modified by: [Jake Finney]
//
// -----------------------------------------------------------------------------
using System.Collections.Generic;

namespace LostRealms.Util {
    [System.Serializable]
    public struct ZoneProgress {
        public int Fireflies;
        public bool HasTablet;
        public int LevelsUnlocked;
    }

    public enum ZoneType {
        Jungle,
        Beach,
        Cave,
        Ice,
        Grasslands
    }

    public class Game_Data {
        public int CoinCount = 0;
        public List<ZoneProgress> ZoneProgessTracker;

        public Game_Data() {
            CoinCount = 0;
            ZoneProgessTracker = new List<ZoneProgress>();
            for (int i = 0; i < 5; i++) {
                ZoneProgessTracker.Add(new ZoneProgress());
            }
        }

        public void UpdateZoneData(ZoneType zone, ZoneProgress newProgress) => ZoneProgessTracker[(int)zone] = newProgress;
    }
}