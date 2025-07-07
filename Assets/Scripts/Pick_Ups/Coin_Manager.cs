using FMODUnity;
using TMPro;
using UnityEngine;

public class Coin_Manager : MonoBehaviour
{
    // -----------------------------------------------------------------------------
    // File: [Chest_Coin]
    // Author: [Ethan Cherrington]
    // Contributors: [Ethan Cherrington,Alex Costin]
    // Created: [27/06/25]
    // Description: [Manager for coins. Counts how many coins are in a level (including in chests) and tracks how many the player has]
    // 
    // Unity Version: [6000.0.37f1]
    // Project: [Lost Realms]
    // 
    // Date last modified: [03/07/25]
    // Last modified by: [Alex Costin]
    //
    // -----------------------------------------------------------------------------

    // Variables
    [HideInInspector] public int totalCoins;
    [HideInInspector] public int playerCoins;
    GameObject[] _chestsInLevel;
    StudioEventEmitter _collectSoundEmitter;
    GameObject _coinChests;

    private void Awake()
    {


    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _collectSoundEmitter = GameObject.Find("Coin_Holder").GetComponent<StudioEventEmitter>();
        GameObject _coinHolder = GameObject.FindGameObjectWithTag("Coin Holder");
        Coin_Holder _coinHolderScript = _coinHolder.GetComponent<Coin_Holder>();
        int _individualCoins = _coinHolderScript.individualCoins;
        totalCoins += _individualCoins;


        GameObject[] _coinChests = GameObject.FindGameObjectsWithTag("Coin Chest");
        _chestsInLevel = _coinChests;
        CountChestCoins();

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
        
        Debug.Log("The player currently has " + playerCoins + " coins.");
        _collectSoundEmitter.Play();
    }



    

}
