// -----------------------------------------------------------------------------
// File: [CannonBall]
// Author: [Mikyle Yakub]
// Contributors: [Mikyle Yakub]
// Created: [03/07/25]
// Description: [Deal damage to breakable wall]
// 
// Unity Version: [6000.0.50f1]
// Project: [Lost Realms]
// 
// Date last modified: [03/07/25]
// Last modified by: [Mikyle Yakub]
//
// -----------------------------------------------------------------------------
using LostRealms.Level;
using UnityEngine;

public class CannonBall : MonoBehaviour
{
    [SerializeField][Tooltip("How much damage to deal to breakable walls")] int damage;
    [SerializeField] bool _setAblaze;
    [SerializeField] float speed;

    [HideInInspector] public bool Launched;
    [HideInInspector] public Transform CannonTransform;

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("BreakableWall") && Launched) 
        {
            collision.gameObject.GetComponent<BreakableWall>().WallTakeDamage(damage);
        }

        try
        {
            if (collision.gameObject.CompareTag("Flammable") && _setAblaze && collision.gameObject.GetComponent<Burnable_Obejct>().State == FlammableType.Doused)
            {
                collision.gameObject.GetComponent<Burnable_Obejct>().UpdateState(FlammableType.Burning);
                Debug.Log("Burnt");
            }
        }
        catch { }

        Launched = false;
    }

    float currentTime;
    private void FixedUpdate()
    {
    }
}
