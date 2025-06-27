using System.Collections.Generic;
using UnityEngine;

public class Coin_Holder : MonoBehaviour
{
    // -----------------------------------------------------------------------------
    // File: [Chest_Coin]
    // Author: [Ethan Cherrington]
    // Contributors: [Ethan Cherrington]
    // Created: [27/06/25]
    // Description: [Counts the total number of coins in a level and passes it to the coin manager.]
    // 
    // Unity Version: [6000.0.37f1]
    // Project: [Lost Realms]
    // 
    // Date last modified: [27/06/25]
    // Last modified by: [Ethan Cherrington]
    //
    // -----------------------------------------------------------------------------

    // Coin Manager Variables
    Coin_Manager _coinManager;

    //public List<GameObject> coinsInLevel = new List<GameObject>();
    private List<Transform> _coinsInLevel = new List<Transform>();
    [HideInInspector] public int individualCoins;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

        GameObject coinManager = GameObject.FindGameObjectWithTag("Coin Manager");
        _coinManager = coinManager.GetComponent<Coin_Manager>();

        foreach (Transform coin in transform)
        {

            _coinsInLevel.Add(coin.transform);

        }

        individualCoins = _coinsInLevel.Count;

        Debug.Log("The number of individual coins is " +  individualCoins);

    }

    public void CoinCollected()
    {

        _coinManager.CoinCollected();

    }

}
