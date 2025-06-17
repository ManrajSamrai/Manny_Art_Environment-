// -----------------------------------------------------------------------------
// File: Swing Mechanic
// Author: Charlie Wargent
// Contributors: N/A
// Created: 10/6/2025
// Description: A dangerous platform that the player can use to climb up terrain but can easily fall off if not careful
//
// Unity Version: 6000.0.50f1
// Project: Lost Realms
//
// Date last modified: 10/6/2025
// Last modified by: Charlie Wargent
//
// -----------------------------------------------------------------------------

using System.Collections;
using UnityEngine;

public class RotatingPlatform : MonoBehaviour
{

    [SerializeField] private Transform m_target;
    private float m_movespeed = 5.0f;
   
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        StartCoroutine(Rotation());

    }

    private IEnumerator Rotation()
    {
        var step = m_movespeed * Time.deltaTime;

        transform.rotation = Quaternion.RotateTowards(transform.rotation, m_target.rotation, step);
        yield return new WaitForSeconds(5);
    }


}
