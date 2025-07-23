using LostRealms.Items;
using LostRealms.Level;
using LostRealms.Player;
using UnityEngine;

public class RockPile : MonoBehaviour, IInteractable
{
    [SerializeField]GameObject player;
    [SerializeField]GameObject rock;
    [SerializeField] int numberOfRocks;
    [SerializeField] float[] scales;

    Player_item_Handler itemHandler;
    Snowball rockInstance;
    private void Start()
    {
        if (scales.Length < numberOfRocks) throw new System.Exception("There must be a scale for every rock");
        itemHandler = player.GetComponent<Player_item_Handler>();
    }

    public void Interact(Player_item_Handler player)
    {
        if (itemHandler.HeldItem != null || numberOfRocks == 0) return;
        numberOfRocks--;
        transform.localScale = transform.localScale * scales[numberOfRocks];
        itemHandler.PickupItem(rockInstance = Instantiate(rock).GetComponent<Snowball>());
        rockInstance.PickUp(itemHandler);

        if (numberOfRocks == 0) Destroy(gameObject);
    }
}
