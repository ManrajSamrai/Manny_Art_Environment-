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

using UnityEngine;

public class RotateLaser : MonoBehaviour
{
    [Header("Rotation settings")]
    [SerializeField] float rotationammount;
    [SerializeField] bool rotatewithe = false;
    [SerializeField] float interactionrange = 3f;

    Transform player;
    private void Start()
    {
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");

        if (playerObj != null)
        {
            player = playerObj.transform;
        }
    }

    private void Update()
    {
        if (rotatewithe && player != null)
        {
            float distance = Vector3.Distance(transform.position, player.position);
            if (distance <= interactionrange && Input.GetKeyDown(KeyCode.E))
            {
                RotateTheLaser();
            }
        }
    }

        public void RotateTheLaser()
        {
            transform.Rotate(0f, rotationammount, 0f);
        }
}
