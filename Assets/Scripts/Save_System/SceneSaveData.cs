// -----------------------------------------------------------------------------
// File: [SceneSaveData]
// Author: [Jake Finney]
// Contributors: [Jake Finney]
// Created: [17/07/2025]
// Description: [The main class objects in the scene will interact with in order to interface with the save system]
// 
// Unity Version: [6000.0.50f1]
// Project: [Lost Realms]
// 
// Date last modified: [18/07/2025]
// Last modified by: [Jake Finney]
//
// -----------------------------------------------------------------------------
using LostRealms.Managers;
using LostRealms.Util;
using UnityEngine;

namespace LostRealms.SaveSystem {
    public class SceneSaveData : MonoBehaviour {
        #region Singleton Shit
        private static SceneSaveData _instance;
        public static SceneSaveData Instance => _instance;
        #endregion
        [field: SerializeField] public ZoneType SceneZoneType { get; private set; }
        [SerializeField, Tooltip("When enabled, prints the save file path into the console on awake.")] private bool _showFilePathOnAwake = false;

        private void Awake() {
            _instance = this;
            Save_Manager.LoadData();
            if (_showFilePathOnAwake) Debug.Log($"File Path: {Application.persistentDataPath}");
        }


        public void FireflyCollected() {
            ZoneProgress progress = Save_Manager.SaveData.ZoneProgessTracker[(int)SceneZoneType];
            Save_Manager.SaveData.UpdateZoneData(SceneZoneType, new ZoneProgress() { Fireflies = progress.Fireflies + 1, HasTablet = progress.HasTablet, LevelsUnlocked = progress.LevelsUnlocked });
            Save_Manager.UpdateData(Save_Manager.SaveData);
        }

        public void TabletCollected() {
            ZoneProgress progress = Save_Manager.SaveData.ZoneProgessTracker[(int)SceneZoneType];
            Save_Manager.SaveData.UpdateZoneData(SceneZoneType, new ZoneProgress() { Fireflies = progress.Fireflies, HasTablet = true, LevelsUnlocked = progress.LevelsUnlocked });
            Save_Manager.UpdateData(Save_Manager.SaveData);
        }

        public void CoinsCollected(int amount = 1) {
            //Game_Data data = Save_Manager.SaveData;
            //data.CoinCount += amount;
            Save_Manager.SaveData.CoinCount += amount;
            Save_Manager.UpdateData(Save_Manager.SaveData);
        }
        public void UnlockLevel(ZoneType zone) {
            ZoneProgress progress = Save_Manager.SaveData.ZoneProgessTracker[(int)zone];
            progress.LevelsUnlocked += 1;
            Save_Manager.SaveData.UpdateZoneData(zone, progress);
            Save_Manager.UpdateData(Save_Manager.SaveData);
        }

        /// <summary>
        /// Returns the number of levels unlocked for the given zone type.
        /// </summary>
        /// <param name="zone"></param>
        /// <returns></returns>
        public int GetUnlockedLevels(ZoneType zone) => Save_Manager.SaveData.ZoneProgessTracker[(int)SceneZoneType].LevelsUnlocked;
        
        public int GetCoinCount() => Save_Manager.SaveData.CoinCount;

        /// <summary>
        /// Returns the overall progress struct for the given zone type. Gives access to the current firefly count for the zone, levels unlocked and if they have the zone chapter's tablet.
        /// </summary>
        /// <param name="zone"></param>
        /// <returns></returns>
        public ZoneProgress GetZoneProgess(ZoneType zone) => Save_Manager.SaveData.ZoneProgessTracker[(int)SceneZoneType];
    }
}