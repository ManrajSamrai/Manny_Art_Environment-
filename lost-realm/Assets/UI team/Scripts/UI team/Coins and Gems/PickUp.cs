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
        }
        else if (gameObject.CompareTag("Coin"))
        {
            Player.PickUpCoin(CoinInfo.value);
        }
        else if (gameObject.CompareTag("Kill brick (testing)"))
        {
            Player.Lives--;
            print("lost a life");
        }
    }
}
