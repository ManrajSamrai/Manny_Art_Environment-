// -----------------------------------------------------------------------------
// File: Bomb Trigger
// Author: Joshua Byrne
// Contributors: [Everyone who's made modifications to this script]
//
// - Josh Byrne
//
//
// Created: 01/08/2025
//
// Description: This is the script that handles the trigger for the bomb to be dropped by the Bomber Enemy.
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

public class BombTrigger : MonoBehaviour
{
    private BomberEnemy EnemyScript; // Reference to the BomberEnemy script
    private bool IsDropping = false; // Set this to true when you want the enemy to drop a bomb



    //
    //
    //                OnTrigger Enter Function               
    //
    //
    // We first check if the object that entered the trigger is tagged as "BomberEnemy".
    // If it is, we check if IsDropping is false to prevent multiple triggers.
    // If both conditions are met, we set IsDropping to true to prevent further triggers,
    // get the BomberEnemy script from the object, and call the DropBomb method on it.
    //

    private void OnTriggerEnter(Collider other) 
    {

        GameObject bomberEnemy = other.gameObject; // Get the GameObject that entered the trigger

        if (other.CompareTag("BomberEnemy") && !IsDropping) // Check if the object is a BomberEnemy and if we are not already dropping a bomb
        {

            IsDropping = true; // Prevent multiple triggers

            EnemyScript = bomberEnemy.GetComponent<BomberEnemy>(); // Get the BomberEnemy script from the object

            EnemyScript.DropBomb(); // Call the DropBomb method on the BomberEnemy script to trigger the bomb drop

            Debug.Log("Bomb triggered by player!");
            
        }
    }

    //
    //
    //                  OnTrigger Exit Function               
    //
    //
    // If that object that exited the trigger is tagged as "BomberEnemy",
    // we reset the IsDropping flag to false. This allows the enemy to drop another bomb
    //

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("BomberEnemy")) // Check if the object that exited the trigger is a BomberEnemy
        {
            IsDropping = false; // Reset the flag when the enemy exits the trigger
        }
    }
}

