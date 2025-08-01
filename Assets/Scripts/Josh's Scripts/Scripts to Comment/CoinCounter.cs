using TMPro; // If using TextMeshPro
using UnityEngine;

public class CoinDisplay : MonoBehaviour
{
    public TextMeshProUGUI coinText;
    private Coin_Manager coinManager;

    void Start()
    {
        coinManager = FindObjectOfType<Coin_Manager>();
    }

    void Update()
    {
        if (coinManager != null && coinText != null)
        {
            coinText.text = "Coins: " + coinManager.playerCoins;
        }
    }
}
