// -----------------------------------------------------------------------------
// File: FallingOutOfMap
// Author: Scott Tinsley
// Contributors: Scott Tinsley
//
//
// Created: 02/06/2025
//
// Description: This script kills the player when they fall below a certain height and also has a function to reset the level
// 
// Unity Version: [6000.0.50f1 Hopefully this is the version you're on]
// Project: [Lost Realms]
// 
// Date last modified: [The date the last changes were made to this script, again in DD/MM/YY format]
//  02/06/2025 
//
//
// Last modified by: [If you're the last person to modify this script, put your name here and update the date above.]
//
// - Scott tinsley



using UnityEngine;
using UnityEngine.SceneManagement;

public class RespawnPlayer : MonoBehaviour
{
    public Transform spawnPoint;  // The spawn point where the player will respawn
    public float fallHeight = -10f;  // Height threshold for falling

    void Update()
    {
        // Check if the player's Y position is below the fall height threshold
        if (transform.position.y < fallHeight)
        {
            // Respawn on the same level
            Reload();
        }
    }

    public void Reload()
    {
        // Get the current scene's name and reload it
        Scene currentScene = SceneManager.GetActiveScene();
        SceneManager.LoadScene(currentScene.name);
    }
}
