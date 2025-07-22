// -----------------------------------------------------------------------------
// File: [Save_Manager]
// Author: [Jake Finney]
// Contributors: [Jake Finney]
// Created: [17/07/2025]
// Description: [Main manager class for handling player save file]
// 
// Unity Version: [6000.0.50f1]
// Project: [Lost Realms]
// 
// Date last modified: [17/07/2025]
// Last modified by: [Jake Finney]
//
// -----------------------------------------------------------------------------

using LostRealms.Util;
using System.IO;
using UnityEngine;

namespace LostRealms.Managers {
    public class Save_Manager {
        public static Game_Data SaveData { get; private set; } = new Game_Data();
        private static string _filePath = Application.persistentDataPath + "/GameData.json";

        public static void UpdateData(Game_Data newData) {
            SaveData = newData;
            //Debug.Log(newData._caveProgress.Gems);
            string json = JsonUtility.ToJson(newData, true);
            File.WriteAllText(_filePath, json);
        }

        public static void LoadData() {
            if (!File.Exists(_filePath)) {
                SaveData = new Game_Data();
                SaveData.UpdateZoneData(ZoneType.Jungle, new ZoneProgress() { LevelsUnlocked = 1 });
                return;
            }
            Game_Data data = JsonUtility.FromJson<Game_Data>(File.ReadAllText(_filePath));
            SaveData = data;
        }
    }
}