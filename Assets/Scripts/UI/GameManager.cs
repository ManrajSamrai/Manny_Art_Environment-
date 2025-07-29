// -----------------------------------------------------------------------------
// File: Game manager
// Author: Charlie Wargent
// Contributors: N/A
// Created: 14@/7/2025
// Description: Used for handling gamestates
// 
// Unity Version: [6000.0.50f1 Hopefully this is the version you're on]
// Project: [Lost Realms]
// 
// Date last modified: 21/7/2025
// Last modified by: Charlie
//
// -----------------------------------------------------------------------------

using UnityEngine;

public class GameManager : MonoBehaviour
{
    private static GameManager _instance;
    public enum CurrentState { StartMenu, LoadingScreen, Playing, Paused, GameOver }

    private void Awake()
    {
        if (_instance == null)
        {
            _instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
