// -----------------------------------------------------------------------------
// File: [Editor_Value_Holder]
// Author: [Jake Finney]
// Contributors: [Jake Finney]
// Created: (21/06/2025]
// Description: [Simple singleton that lets the custom editor tool save its values when the user closes the window.]
// 
// Unity Version: [6000.0.50f1]
// Project: [Lost Realms]
// 
// Date last modified: [21/06/2025]
// Last modified by: [Jake Finney]
//
// -----------------------------------------------------------------------------
using UnityEditor;
using UnityEngine;

#if UNITY_EDITOR
namespace LostRealms.CustomEditors {
    [FilePath("LostRealmsEditor/Ice_Tool_Values.txt", FilePathAttribute.Location.PreferencesFolder)]
    public class Editor_Value_Holder : ScriptableSingleton<Editor_Value_Holder> {
        public Color HeatSourceColour = new Color(1f, 0.2705882f, 0f, 1f);
        public Vector3 LevelBounds = new Vector3(14, 12, 14);

        public void Modify() {
            Save(true);
        }
    }
}
#endif