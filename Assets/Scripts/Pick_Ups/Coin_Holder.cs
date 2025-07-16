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
    // Date last modified: [16/07/25]
    // Last modified by: [Ethan Cherrington]
    //
    // -----------------------------------------------------------------------------

    // Coin Manager Variables
    Coin_Manager _coinManager;

    private List<Transform> _coinsInLevel = new List<Transform>();
    private List<Transform> _gemsInlevel = new List<Transform>();

    [HideInInspector] public int individualCoins;
    [HideInInspector] public int individualFireFlies;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

        GameObject coinManager = GameObject.FindGameObjectWithTag("Coin Manager");
        _coinManager = coinManager.GetComponent<Coin_Manager>();

        foreach (Transform pickuppable in transform)
        {

            if(pickuppable.CompareTag("Coin"))
            {

                _coinsInLevel.Add(pickuppable);

            }
            else if(pickuppable.CompareTag("FireFly"))
            {

                _gemsInlevel.Add(pickuppable);

            }

        }

        individualCoins = _coinsInLevel.Count;
        individualFireFlies = _gemsInlevel.Count;

        Debug.Log("The number of individual coins is " +  individualCoins);
        Debug.Log("The number of individual fireflies is " + individualFireFlies);

    }

    public void CoinCollected()
    {

        _coinManager.CoinCollected();

    }
    public void FireFlyCollected()
    {

        _coinManager.FireFlyCollected();

    }

}
