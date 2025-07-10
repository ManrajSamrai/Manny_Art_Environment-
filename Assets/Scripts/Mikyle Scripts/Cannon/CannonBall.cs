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
using LostRealms.Items;
using LostRealms.Level;
using LostRealms.Player;
using UnityEngine;

public partial class CannonBall : Pickupable_Item_Base
{
    [SerializeField][Tooltip("How much damage to deal to breakable walls")] int damage;
    [SerializeField] bool _setAblaze;

    [Header("Custom Properties")]
    [Tooltip("Decides whether or not to use custom properties for this cannon ball\n\nDefaults to properties specified on cannon")] public bool UseCustomProperties;
    public float Speed;
    [Tooltip("Whether or not to ease out the speed of the ball")] public bool EaseOut;
    [Tooltip("Has no effect if 'Ease Out' is unticked")] public AnimationCurve EaseOutCurve;
    [HideInInspector] public bool Launched;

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
    }

    public override void PickUp(Player_item_Handler player)
    {
        transform.parent = player.transform;
        transform.localPosition = transform.up * 2;
    }

    public override void Drop(Player_item_Handler player)
    {
        base.Drop(player);
    }
}
