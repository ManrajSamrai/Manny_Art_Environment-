// -----------------------------------------------------------------------------
// File: Main Menu Manager 
// Author: Charlie W     
// Contributors: N/A
// Created:25/06/25
// Description: Used to handle the main menu of the game, including starting the game, exiting, and other menu-related functions.
// 
// Unity Version: [6000.0.36f1 need to update]
// Project: [Lost Realms]
// 
// Date last modified: 25/06
// Last modified by: Charlie W
//
// -----------------------------------------------------------------------------

using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuManager : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
        
    }


    public void NewGame()
    {
        // SceneManager.LoadScene("Scene 1"); // Used for debug purposes will change
    }


    public void Quit()
    {
        Application.Quit();
    }



    void Update()
    {
        
    }
}
