// -----------------------------------------------------------------------------
// File: KillPlayerProjectile
// Author: Scott Tinsley
// Contributors: Scott Tinsley
//
//
// Created: 02/06/2025
//
// Description: This script kills the player when the projectile hits but could be used for alternative things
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

public class KillPlayerProjectile : MonoBehaviour
{

    public void Reload()
    {
        //ThisFunction restarts the level
        Scene currentScene = SceneManager.GetActiveScene();
        SceneManager.LoadScene(currentScene.name);
    }
    private void OnTriggerEnter(Collider collision)
    {
        if (collision.gameObject.name == "ThirdPersonController_LITE")
        {
            Debug.Log("CharacterHit");
            Destroy(gameObject);
            //Reload();
        }
        else
        {
            Destroy(gameObject);
        }

        }
}

