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
        //mesh.SetActive(false);
        player = GameObject.FindWithTag("Player")?.transform;
        startY = transform.position.y;
    }

    private void Update()
    {
        if(!ispounced)
        {
            float distance = Vector3.Distance(transform.position, player.position);
            if(distance <= detectionradius)
            {
                Pounce();
            }
        }

        else
        {
            if (pounceprogress < 1f)
            {
                pounceprogress += Time.deltaTime / pounceduration;
            }

            Vector3 flatPos = Vector3.Lerp(startPosition, endPosition, pounceprogress);

            float arc = 4 * arcHeight * (pounceprogress * (1 - pounceprogress));

            flatPos.y = startY + arc;
            transform.position = flatPos;
        }
    }

    private void OnValidate()
    {
        if (player == null)
        {
            Debug.Log("PouncingEnemy - Player is not assigned");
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

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, detectionradius);
    }

}
