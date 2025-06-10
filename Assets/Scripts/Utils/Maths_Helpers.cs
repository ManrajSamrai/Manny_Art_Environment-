// -----------------------------------------------------------------------------
// File: [Maths_Helpers]
// Author: [Jake Finney]
// Contributors: [Jake Finney]
// Created: [10/06/2025]
// Description: [Internal class for helping with some vector math functions.]
// 
// Unity Version: [6000.0.50f1]
// Project: [Lost Realms]
// 
// Date last modified: [10/06/2025]
// Last modified by: [Jake Finney]
//
// -----------------------------------------------------------------------------
using UnityEngine;

namespace LostRealms.Util {
    internal class Maths_Helpers {
        public static Vector2 RotateVector2(Vector2 vector, float angle) {
            return new Vector2(
                vector.x * Mathf.Cos(angle) - vector.y * Mathf.Sin(angle),
                vector.x * Mathf.Sin(angle) + vector.y * Mathf.Cos(angle)
            );
        }
        /// <summary>
        /// Rotate the input vector into isometric space. (Rotated by 45 degrees)
        /// </summary>
        /// <param name="vector"></param>
        /// <returns></returns>
        public static Vector3 RotateVector3Iso(Vector3 vector) {
            Quaternion rot = Quaternion.Euler(0, 45, 0);
            Matrix4x4 rotMatrix = Matrix4x4.Rotate(rot);
            return rotMatrix.MultiplyPoint3x4(vector);
        }
    }
}
