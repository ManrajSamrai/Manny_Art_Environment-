// -----------------------------------------------------------------------------
// File: Main Menu Manager
// Author: Charlie Wargent
// Contributors: N/A
// Created: 8/7/2025
// Description: Used to store the different states in the menu such as starting the game, quitting, etc.
// 
// Unity Version: [6000.0.50f1 Hopefully this is the version you're on]
// Project: [Lost Realms]
// 
// Date last modified: 9/7/2025
// Last modified by: Charlie
//
// -----------------------------------------------------------------------------

using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{

    void Start()
    {
        
    }

    public void GameStart()
    {
        SceneManager.LoadScene("GameScene");
    }

    public void GameQuit()
    {
        Application.Quit();
    }


}
