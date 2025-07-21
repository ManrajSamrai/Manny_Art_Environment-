using LostRealms.Items;
using LostRealms.Level;
using LostRealms.Player;
using UnityEngine;
using UnityEngine.InputSystem;

public class RockPile : CoreInputs, IInteractable
{
    [SerializeField]GameObject player;
    [SerializeField]GameObject rock;

    Player_item_Handler itemHandler;
    GameObject rockInstance;
    private void Start()
    {
        itemHandler = player.GetComponent<Player_item_Handler>();
    }
    protected override void OnInteract(InputAction.CallbackContext context)
    {

    }

    public void Interact(Player_item_Handler player)
    {
        if (itemHandler.HeldItem != null) return;
        itemHandler.PickupItem((rockInstance = Instantiate(rock)).GetComponent<Snowball>());
        rockInstance.transform.parent = player.transform;
        rockInstance.transform.position = player.transform.position + transform.up * 2;
    }
}
