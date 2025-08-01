// -----------------------------------------------------------------------------
// File: Hat Save Controller
// Author: Joshua Byrne
// Contributors: [Everyone who's made modifications to this script]
//
// - Josh Byrne
//
//
// Created: 01/08/2025
//
// Description: This is a script that is used to save and load the player's hat unlocks.
// 
// Unity Version: [6000.0.50f1 Hopefully this is the version you're on]
// Project: [Lost Realms]
// 
// Date last modified: [The date the last changes were made to this script, again in DD/MM/YY format]
//  01/08/2025 
//  
//
//
// Last modified by: [If you're the last person to modify this script, put your name here and update the date above.]
//
// - Josh

using UnityEngine;

public class LevelSaveController : MonoBehaviour
{
    //
    //
    //                Unlock Hat Function               
    //
    //
    // We save the player's hat unlock status using PlayerPrefs.
    // The key is constructed using the hatName parameter, and we set the value to 1 to indicate that the hat is unlocked.
    // We also ensure that the key exists by retrieving it with a default value of 0.
    //

    public static void UnlockHat(string hatName)
    {
        PlayerPrefs.SetInt($"HatUnlocked_{hatName}", 1); // Set the hat as unlocked
        PlayerPrefs.GetInt($"HatUnlocked_{hatName}", 0); // Ensure the key exists
        PlayerPrefs.Save(); // Save the changes to PlayerPrefs
        Debug.Log("Level " + hatName + " has been unlocked."); 
    }

    //
    //
    //                Is Hat Unlocked Function               
    //
    //
    // We check if a hat is unlocked by retrieving its status from PlayerPrefs.
    //

    public static bool IsHatUnlocked(string hatName) 
    {
        return PlayerPrefs.GetInt($"HatUnlocked_{hatName}", 0) == 1; // Check if the hat is unlocked
    }



}
