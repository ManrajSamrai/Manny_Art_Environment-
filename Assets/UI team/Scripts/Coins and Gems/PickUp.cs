using GameVariables;
using UnityEngine;

public class PickUp : MonoBehaviour
{
    public PlayerData Player; // For updating stats
    public CoinInfo CoinInfo;


    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

    }

    void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) { return; }
        Player = other.gameObject.GetComponent<PlayerData>();
        if (gameObject.CompareTag("Gem"))
        {
            Player.PickUpGem(1);
            print("NICE");
        }
        else if (gameObject.CompareTag("Coin"))
        {
            print("Grabbed a coin");
            Player.PickUpCoin(CoinInfo.value);
        }
    }
}
