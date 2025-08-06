using FMODUnity;
using LostRealms.SaveSystem;
using TMPro;
using UnityEngine;

public class Coin_Manager : MonoBehaviour
{
    // -----------------------------------------------------------------------------
    // File: [Chest_Coin]
    // Author: [Ethan Cherrington]
    // Contributors: [Ethan Cherrington, Alex Costin]
    // Created: [27/06/25]
    // Description: [Manager for coins. Counts how many coins are in a level (including in chests) and tracks how many the player has]
    // 
    // Unity Version: [6000.0.37f1]
    // Project: [Lost Realms]
    // 
    // Date last modified: [30/07/25]
    // Last modified by: [Ethan Cherrington]
    // Notes: Added support for the save system.
    // Got a reference to the Coin_Firefly_UI_Script.
    // -----------------------------------------------------------------------------

    // Variables
    [HideInInspector] public int totalCoins;
    [HideInInspector] public int playerCoins;

    [HideInInspector] public int totalGems;
    [HideInInspector] public int playerFireFlies;

    [SerializeField] GameObject _coinFireflyUI;
    Coin_Firefly_UI_Script _uiScript;

    GameObject[] _chestsInLevel;

    GameObject _coinChests;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        GameObject _coinHolder = GameObject.FindGameObjectWithTag("Coin Holder");
        Coin_Holder _coinHolderScript = _coinHolder.GetComponent<Coin_Holder>();
        int _individualCoins = _coinHolderScript.individualCoins;
        int _individualFireFlies = _coinHolderScript.individualFireFlies;
        totalGems += _individualFireFlies;
        totalCoins += _individualCoins;


        GameObject[] _coinChests = GameObject.FindGameObjectsWithTag("Coin Chest");
        _chestsInLevel = _coinChests;
        CountChestCoins();

        _uiScript = _coinFireflyUI.GetComponent<Coin_Firefly_UI_Script>();

    }

    void CountChestCoins()
    {

        foreach (GameObject _chest in _chestsInLevel)
        {

            Chest_Script _chestScript = _chest.GetComponent<Chest_Script>();
            int _chestCoins = _chestScript.numberOfCoins;
            totalCoins += _chestCoins;

        }

    }

    public void CoinCollected()
    {

        playerCoins += 1;
        if (SceneSaveData.Instance != null) SceneSaveData.Instance.CoinsCollected(1);
        _uiScript.CollectedACoin();
        Debug.Log("The player currently has " + playerCoins + " coins.");

    }

    public void FireFlyCollected()
    {

        playerFireFlies += 1;
        if (SceneSaveData.Instance != null) SceneSaveData.Instance.FireflyCollected();
        _uiScript.CollectedAFireFly();
        Debug.Log("The player currently has " + playerFireFlies + " Fire flies.");

    }

}
