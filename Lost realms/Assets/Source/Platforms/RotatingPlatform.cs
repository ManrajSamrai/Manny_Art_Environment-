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
    private float m_movespeed = 5.0f;
    private float m_smoothness = 1.0f;

    Quaternion m_startrotation = Quaternion.identity;
    Quaternion m_endrotation = Quaternion.Euler(0, 90, 0);


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        StartCoroutine(Rotation());

    }

    private IEnumerator Rotation()
    {
        while (true)
        {
            transform.rotation = Quaternion.Euler(m_startrotation.x, m_startrotation.y, m_startrotation.z * Time.deltaTime * m_movespeed);
            yield return new WaitForSeconds(5);
        }
    }


}
