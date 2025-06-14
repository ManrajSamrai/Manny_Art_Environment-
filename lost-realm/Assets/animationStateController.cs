// -----------------------------------------------------------------------------
// File: animationStateController 
// Author: Nawraa A     
// Contributors: Jaedon D
// Created: 01/06/25
// Description: this script helps control the animation state of the player and also consuming/respawning the gem
// 
// Unity Version: [6000.0.37f1 Hopefully this is the version you're on]
// Project: [Lost Realms]
// 
// Date last modified: N/A
// Last modified by: N/A
//
// -----------------------------------------------------------------------------

using UnityEngine;
using System.Collections;
using GameVariables;

public class animationStateController : MonoBehaviour
{
    public PlayerData Player; // For updating stats
    Animator animator;
    int isWalkingHash;
    public float moveSpeed = 2.0f;

    void Start()
    {
        animator = GetComponent<Animator>();
        isWalkingHash = Animator.StringToHash("isWalking");
        Player = gameObject.AddComponent<PlayerData>();
    }

    void Update()
    {
        // Input
        float horizontal = Input.GetAxis("Horizontal"); // A/D or Left/Right arrows
        float vertical = Input.GetAxis("Vertical");     // W/S or Up/Down arrows

        Vector3 direction = new Vector3(horizontal, 0, vertical).normalized;

        // Move the player
        if (direction.magnitude >= 0.1f)
        {
            //walking animation
            animator.SetBool(isWalkingHash, true);

            // player movement and player facing movemenet direction
            transform.Translate(direction * Time.deltaTime * 2f, Space.World);
            transform.forward = direction;
        }
        else
        {
            animator.SetBool(isWalkingHash, false);
        }
    }
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Gem"))
        {
            StartCoroutine(RespawnGem(other.gameObject));
            Player.PickUpGem();
        }
    }

    IEnumerator RespawnGem(GameObject gem)
    {
        gem.SetActive(false);                    // Hide gem
        yield return new WaitForSeconds(3f);     // Wait 3 seconds
        gem.SetActive(true);                     // Show gem again
    }
 }