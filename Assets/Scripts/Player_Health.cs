using System;
using UnityEngine;

public class Player_Health : MonoBehaviour
{
    // -----------------------------------------------------------------------------
    // File: [Player_Health]
    // Author: [George Barrett]
    // Contributors: [George Barrett]
    // Created: [25/06/25]
    // Description: [Script to detect players lives]
    // 
    // Unity Version: [6000.0.50f1]
    // Project: [Lost Realms]
    // 
    // Date last modified: [02/07/25]
    // Last modified by: [George Barrett]
    //
    // -----------------------------------------------------------------------------

    [SerializeField]
    private Vector3 _respawnLocation;
    [SerializeField]
    private int _totalHits;
    [SerializeField]
    private int _remainingHits;

    private Rigidbody_Player_Controller _playerScript;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _playerScript = GetComponent<Rigidbody_Player_Controller>();

        _remainingHits = _totalHits;

    }

    // Update is called once per frame
    void Update()
    {
        
    }

    /// <summary>
    /// Public funtion to register when the player takes damage
    /// </summary>
    public void PlayerTakeDamage()
    {
        _remainingHits--;
        CheckPlayerHits();
    }

    private void CheckPlayerHits()
    {
        if (_remainingHits <= 0)
        {
            // TODO: player death
            Debug.Log("Player Died");
            PlayerRespawn();
        }
        else
        {
            //TODO: Player hat falling off
            Debug.Log("Hat falls off");
        }
    }

    private void PlayerRespawn()
    {
        _remainingHits = _totalHits;
        //TODO: Work out how to respawn player
        _playerScript.Respawn(_respawnLocation);
    }
}
