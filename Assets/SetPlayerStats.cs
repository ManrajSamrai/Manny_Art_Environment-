using UnityEngine;
using GameVariables;

public class SetPlayerStats : MonoBehaviour
{
    PlayerData Player;
    Coin_Script _coinScript;
    GemSpinFloat _gemScript;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Player = gameObject.AddComponent<PlayerData>();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Coin"))
        {
            _coinScript = other.GetComponent<Coin_Script>();
            if (_coinScript.canBeCollected == false) { return; }
            Player.PickUpCoin(_coinScript._coinInfo.value, other.gameObject);
        }
        else if (other.CompareTag("Gem"))
        {
            _gemScript = other.GetComponent<GemSpinFloat>();
            if (_gemScript.canBeCollected == false) { return; }
            Player.PickUpGem(1, other.gameObject);
        }
    }
}
