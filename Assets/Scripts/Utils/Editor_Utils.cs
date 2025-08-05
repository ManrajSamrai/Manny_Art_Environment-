// -----------------------------------------------------------------------------
// File: [Editor_Utils]
// Author: [Jake Finney]
// Contributors: [Jake Finney]
// Created: [21/06/2025]
// Description: [A simple utility class for use with editor tools.]
// 
// Unity Version: [6000.0.50f1]
// Project: [Lost Realms]
// 
// Date last modified: [21/06/2025]
// Last modified by: [Jake Finney]
//
// -----------------------------------------------------------------------------
using UnityEngine;
using UnityEditor;

#if UNITY_EDITOR
namespace Assets.Scripts.Utils {
    public class Editor_Utils {

        /// <summary>
        /// Print all property paths for the selected object to the console. Useful for finding backing fields for any property with a get/setter.
        /// </summary>
        /// <param name="serializedObject"></param>
        public void PrintPropertyPaths(SerializedObject serializedObject) {
            using var iterator = serializedObject.GetIterator();
            if (iterator.Next(true)) {
                do Debug.Log(iterator.propertyPath);
                while (iterator.Next(false));
            }
        }
    }
}
#endif