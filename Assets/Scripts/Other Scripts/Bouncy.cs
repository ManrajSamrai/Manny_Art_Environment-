// -----------------------------------------------------------------------------
// File: [Bouncy]
// Author: [Mikyle Yakub]
// Contributors: [Mikyle Yakub]
// Created: [02/06/25]
// Description: [Bounces player in direction of y axis]
// 
// Unity Version: [6000.0.30f1]
// Project: [Lost Realms]
// 
// Date last modified: [02/06/25]
// Last modified by: [Mikyle Yakub]
//
// -----------------------------------------------------------------------------

using UnityEngine;

public class Bouncy : MonoBehaviour
{
    [SerializeField] int force = 1000;
    private void OnTriggerStay(Collider other)
    {
        Rigidbody rb = other.GetComponent<Rigidbody>();
        if (rb == null) return;
        rb.AddForce(force * transform.up, ForceMode.Force);
    }
}
