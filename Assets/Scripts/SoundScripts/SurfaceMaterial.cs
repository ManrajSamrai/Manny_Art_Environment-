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
// Date last modified: [05/08/2025]
// Last modified by: [Alex Costin]
//
// -----------------------------------------------------------------------------
public class SurfaceMaterial : MonoBehaviour
{

    public enum Material { Empty, Wood, Mud, Water, Sand, Grass, Stone, Snow};
    public Material SurfaceType;

    // solution 1


    //Renderer _surfaceRenderer;
    //string _textureName;


    /*  private void Awake()
      {
          _surfaceRenderer = GetComponent<Renderer>();

      }

      private void Start()
      { 
          _textureName = _surfaceRenderer.sharedMaterial.name;
          //Debug.Log(_textureName);

          if (_textureName == "sandtexturefinal") 
          {

              SurfaceType = Material.Sand;

          }



      }

      /*void NameTraversal() 
      {
          for (int i = 0; i < 3; i++) 
          {
              _surfaceName += _textureName[i];

          }

      }*/

    //Solution3 in another script

    /*
     [SerializeField]
    private List<Material> listOMats = new List<Material>();
    private List<Material> RefinedMats = new List<Material>();
 
    private void Awake()
    {
        GameObject[] gos = FindObjectsByType<GameObject>(FindObjectsInactive.Include, FindObjectsSortMode.None);
        foreach (GameObject go in gos)
        {
            if (go.GetComponent<Material>() != null && listOMats.Contains(go.GetComponent<Material>()))
            {
                RefinedMats.Add(go.GetComponent<Material>());
            }
        }
        RefinedMats.Sort();
        foreach(Material mat in RefinedMats)
        {
            if (mat.name.Contains("stone") || mat.name.Contains("cliff"))
            {
                //SEND TO THE STONE DIMENSION
            }
 
        }
    }
}
     
     */

}
