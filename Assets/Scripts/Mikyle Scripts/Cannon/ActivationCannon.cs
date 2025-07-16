using LostRealms.Player;
using UnityEngine;

namespace LostRealms.Level.Cannons
{
    public class ActivationCannon : Cannon
    {
        [SerializeField] bool canBeLoaded;
        public override void Interact(Player_item_Handler player)
        {
            if (!canBeLoaded)
            {
                Fired = false;
                Debug.Log("Goodbye");
                return;
            }

            SharedInteract(player);
        }
    }
}
