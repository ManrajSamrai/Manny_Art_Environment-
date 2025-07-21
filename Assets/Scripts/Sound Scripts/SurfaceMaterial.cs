using UnityEngine;
// -----------------------------------------------------------------------------
// File: [SurfaceMaterial]
// Author: [Alex Costin]
// Contributors: [Alex Costin, Mattia Colombo]
// Created: [30/06/2025]
// Description: [determines the footsteps played based on surface]
// 
// Unity Version: [6000.0.50f1]
// Project: [Lost Realms]
// 
// Date last modified: [01/07/2025]
// Last modified by: [Alex Costin]
//
// -----------------------------------------------------------------------------
public class SurfaceMaterial : MonoBehaviour
{

    public enum Material { Empty, Wood, Mud, Water, Sand, Grass, Stone,};
    public Material SurfaceType;
}
