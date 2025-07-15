// -----------------------------------------------------------------------------
// File: RotateLaser
// Author: Scott Tinsley
// Contributors: Scott Tinsley
//
//
// Created: 08/07/2025
//
// Description: This script is simple its a  function that rotates a object 60 degrees on the y axis.
// 
// Unity Version: [6000.0.50f1 Hopefully this is the version you're on]
// Project: [Lost Realms]
// 
// Date last modified: [The date the last changes were made to this script, again in DD/MM/YY format]
//
//  08/07/2025
//  15/07/2025
//
// Last modified by: [If you're the last person to modify this script, put your name here and update the date above.]
//
// - Scott

using LostRealms.Level;
using UnityEngine;

public class RotateLaser : Switchable_Base
{
    [Header("Rotation settings")]
    [SerializeField] float rotationammount;
    [SerializeField] bool rotatewithe = false;
    [SerializeField] float interactionrange = 3f;

    Transform player;
    private void Start()
    {
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player"); //Assigning playerObj as the gameobject witht the tag player.

        if (playerObj != null)
        {
            player = playerObj.transform;
        }
    }

    private void Update()
    {
        if (rotatewithe && player != null) //Is rotate with bool ture and can it find a player.
        {
            float distance = Vector3.Distance(transform.position, player.position);
            if (distance <= interactionrange && Input.GetKeyDown(KeyCode.E)) //If the player presses E within the interaction range and rotatewithe bool is true.
            {
                RotateTheLaser();
            }
        }
    }

    public override void Switch(uint pathIndex = 0) //Usings jakes lever system to move the laser.
    {
        RotateTheLaser();
    }

    public void RotateTheLaser()
    {
        transform.Rotate(0f, rotationammount, 0f); //Rotates only one axis but that axis is controled by a variable.
    }
}
