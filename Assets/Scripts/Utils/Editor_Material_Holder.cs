using UnityEngine;
using System.Collections.Generic;

namespace LostRealms.Util
{
    public class Editor_Material_Holder : MonoBehaviour
    {

        [System.Serializable]
        internal struct SoundTextureStruct
        {
            public Texture Texture;
            public SurfaceMaterial.Material SurfaceMaterial;
        }

        [SerializeField] private List<SoundTextureStruct> _soundTextures;

        public SurfaceMaterial.Material GetSoundMaterial(GameObject obj)
        {
            if (!obj.TryGetComponent(out Renderer renderer)) return SurfaceMaterial.Material.Empty;

            Texture texture = renderer.sharedMaterial.mainTexture;

            for (int x = 0; x < _soundTextures.Count; x++)
            {
                if (_soundTextures[x].Texture != texture) continue;
                return _soundTextures[x].SurfaceMaterial;
            }

            return SurfaceMaterial.Material.Empty;
        }


        //This is fuckin disgusting but it only runs in the editor tool so fuck it
        //public SurfaceMaterial.Material GetSoundMaterial_Obsolete(GameObject obj)
        //{
        //    if (!obj.TryGetComponent(out Renderer render)) return SurfaceMaterial.Material.Empty;

        //    Material mat = render.sharedMaterial;
        //    Debug.Log(mat);

        //    if (SandMaterials.Contains(mat) || GrassMaterials.Contains(mat))
        //    {
        //        return SandMaterials.Contains(mat) ? SurfaceMaterial.Material.Sand : SurfaceMaterial.Material.Grass;
        //    }

        //    if (SnowMaterials.Contains(mat) || StoneMaterials.Contains(mat))
        //    {
        //        //return SurfaceMaterial.Material.Ice;
        //        return SnowMaterials.Contains(mat) ? SurfaceMaterial.Material.Empty : SurfaceMaterial.Material.Stone;
        //    }

        //    if (WaterMaterials.Contains(mat) || WoodMaterials.Contains(mat))
        //    {
        //        return WaterMaterials.Contains(mat) ? SurfaceMaterial.Material.Water : SurfaceMaterial.Material.Wood;
        //    }
            
        //    if (MudMaterials.Contains(mat)) return SurfaceMaterial.Material.Mud;

        //    return SurfaceMaterial.Material.Empty;

        //}
    }
}