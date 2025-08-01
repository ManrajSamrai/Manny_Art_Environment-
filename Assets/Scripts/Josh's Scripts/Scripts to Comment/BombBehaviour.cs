// -----------------------------------------------------------------------------
// File: Bomb Behaviour
// Author: Joshua Byrne
// Contributors: [Everyone who's made modifications to this script]
//
// - Josh Byrne
//
//
// Created: 01/08/2025
//
// Description: This is the script that handles the behaviour of the bomb thats dropped.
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
using System.Collections.Generic;
using System.Collections;

public class BombBehaviour : MonoBehaviour
{

    [Range(0f, 5f)]public float explosionTimer = 0.1f; // Time before the bomb explodes
    [Range(0f, 5f)] public float explosionRadius = 1f; // Radius of the explosion effect

    public ParticleSystem explosionEffect; // Assign an explosion effect in the inspector

    private Player_Health playerHealth; // Reference to the player's health script


    //
    //
    //                  OnCollisionEnter Function               
    //
    //
    // This function is called when the bomb collides with something in the game world.
    // In which it then calls the Explode method to handle the explosion logic.
    //

    private void OnCollisionEnter(Collision collision) 
    {
        Explode(); // Call the Explode method when the bomb collides with something
    }



    //
    //
    //                  Explode Function               
    //
    //
    // This function is responsible for handling the explosion logic.
    // It starts a coroutine that waits for a specified time before destroying the bomb.
    //

    void Explode()
    {
        StartCoroutine(WaitAndDestroy(explosionTimer)); // Start the coroutine to wait and destroy the bomb after 2 seconds
    }



    //
    //
    //                  Bomb Coroutine              
    //
    //
    // This coroutine waits for the waittime and then spawns an explosion effect.
    // It then makes sure that the effect is placed the right way up and plays the effect.
    // It then destroys the explosion effect. After that it makes an array of colliders that are within the explosion radius.
    // It then loops through the colliders and checks if they have the tag "Player".
    // If they do, it gets the Player_Health component from the collider and calls the PlayerTakeDamage method on it.
    // Then it destroys the bomb game object itself after the explosion effect has played.
    //


    IEnumerator WaitAndDestroy(float waitTime)
    {

        yield return new WaitForSeconds(waitTime); // Wait for the specified time before proceeding

        Quaternion rotation = Quaternion.Euler(-90f, 0f, 0f); // Set the rotation to make sure the effect is placed the right way up

        
        ParticleSystem explosion = Instantiate(explosionEffect, transform.position, rotation); // Instantiate the explosion effect at the bomb's position with the specified rotation
        explosion.Play(); // Play the explosion effect

        
        Destroy(explosion.gameObject, explosion.main.duration + explosion.main.startLifetime.constantMax); // Destroy the explosion effect after its duration plus its start lifetime

        Collider[] hits = Physics.OverlapSphere(transform.position, explosionRadius); // Get all colliders within the explosion radius

        foreach (Collider hit in hits) // Loop through each collider within the explosion radius
        {
            if (hit.CompareTag("Player")) // Check if the collider has the tag "Player"
            {
                Debug.Log("Player hit by explosion!");

                playerHealth = hit.GetComponent<Player_Health>(); // Get the Player_Health component from the collider

                playerHealth.PlayerTakeDamage(); // Call the PlayerTakeDamage method on the Player_Health component to apply damage

                break; // Only need to detect once
            }
        }

        Destroy(gameObject); // Destroy the bomb after a delay
    }



    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, explosionRadius);
    }



}
