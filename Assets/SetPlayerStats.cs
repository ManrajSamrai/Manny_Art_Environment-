using UnityEngine;
using GameVariables;

public class SetPlayerStats : MonoBehaviour
{
    PlayerData Player;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Player = gameObject.AddComponent<PlayerData>();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Coin"))
        {
            Player.PickUpCoin(other.GetComponent<CoinInfo>().value, other.gameObject);
        }
        else if (other.CompareTag("Gem"))
        {
            Player.PickUpGem(1, other.gameObject);
        }
    }
}
