// -----------------------------------------------------------------------------
// File: PounceEnemy
// Author: Scott Tinsley
// Contributors: [Everyone who's made modifications to this script]
//
// - Scott Tinsley
//
// Created: 09/06/2025
//
// Description: This enemy stays still until the chracter gets too close and then it pounces.
// 
// Unity Version: [6000.0.50f1 Hopefully this is the version you're on]
// Project: [Lost Realms]
// 
// Date last modified: [The date the last changes were made to this script, again in DD/MM/YY format]
//  09/06/2025 
//
//
// Last modified by: [If you're the last person to modify this script, put your name here and update the date above.]
//
// - Scott tinsley

using UnityEngine;
using System.Collections;


public class PouncingEnemy : MonoBehaviour
{
    [Header("Enemy variables")]
    [Range(0f,100f)]
    [SerializeField] float detectionradius = 3f;
    [SerializeField] float pouncespeed = 5f;
    [SerializeField] float pouncedistance = 5f;
    [SerializeField] GameObject mesh;
    [SerializeField] Transform player;
    [SerializeField] bool movetoplayer;
    [SerializeField] float arcHeight = 2f;
    private Vector3 startPosition;
    private Vector3 endPosition;
    private float pounceprogress = 0f;
    private float pounceduration = 0.5f;
    private Vector3 pouncedirection;
    private bool ispounced;
    private float startY;
    

    private void Start()
    {
        player = GameObject.FindWithTag("Player")?.transform; //Force the player to be assigned to the player variable
        startY = transform.position.y;
    }

    private void Update()
    {
        if(!ispounced)
        {
            float distance = Vector3.Distance(transform.position, player.position);
            if(distance <= detectionradius) //If the player is within the detection radius is calls pounce
            {
                StartCoroutine(pouncecooldown());
            }
        }

        else
        {
            if (pounceprogress < 1f)
            {
                pounceprogress += Time.deltaTime / pounceduration;
            }

            Vector3 flatPos = Vector3.Lerp(startPosition, endPosition, pounceprogress); //Puches the enemy to the player

            float arc = 4 * arcHeight * (pounceprogress * (1 - pounceprogress)); //It checks the arc height which is a variable that the player can change how high the pounce is

            flatPos.y = startY + arc;
            transform.position = flatPos;
        }
    }

    private void OnValidate()
    {
        if (player == null)
        {
            Debug.Log("PouncingEnemy - Player is not assigned"); //Ensure the player is assigned if not it alerts the developers
        }
    }

    void Pounce()
    {
        ispounced = true;

       startPosition = transform.position;
       Vector3 direction = (player.position - startPosition).normalized;

        endPosition = startPosition + direction * Mathf.Min(pouncedistance, Vector3.Distance(startPosition, player.position));

       endPosition.y = startY;
    }

    IEnumerator pouncecooldown()
    {
        Pounce();
        yield return new WaitForSeconds(2f);
        Pounce();
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, detectionradius); //Shows the radius
    }

}
