// -----------------------------------------------------------------------------
// File: GemSpinFloat
// Author: Nawraa A     
// Contributors: N/A
// Created: 01/06/25
// Description: script makes the gem float and spin for a lil fancy effect
// 
// Unity Version: [6000.0.37f1 Hopefully this is the version you're on]
// Project: [Lost Realms]
// 
// Date last modified: 21/07/25
// Last modified by: Jaedon D
//
// -----------------------------------------------------------------------------
using System;
using System.Collections;
using UnityEngine;

public class GemSpinFloat : MonoBehaviour
{
    // Gem info
    public bool canBeCollected = true;
    public CoinInfo _gemInfo;


    public float rotationSpeed = 50f;       // Degrees per second
    public float floatSpeed = 1f;           // Speed of the up-down motion
    private BoxCollider _collider;
    private Rigidbody _rb;
    private bool collected = false;
    [SerializeField, Range(0, 1f)] private float floatAmplitude =  0.5f;     // Height of floating

    private Vector3 initialPosition;

    void Start()
    {
        initialPosition = transform.position;
        _rb = GetComponent<Rigidbody>();
        _collider = GetComponent<BoxCollider>();
    }

    void Update()
    {
        // Rotate around Y-axis
        transform.Rotate(Vector3.up, rotationSpeed * Time.deltaTime);

        // Float up and down
        if (collected) { return; }
        float newY = initialPosition.y + Mathf.Sin(Time.time * floatSpeed) * floatAmplitude;
        transform.position = new Vector3(transform.position.x, newY, transform.position.z);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            GemCollected();
        }
    }

    private void GemCollected()
    {
        collected = true;
        _collider.enabled = false;
        _rb.useGravity = true;
        rotationSpeed = 400f;
        _rb.AddForce(0f, 7.5f, 0f, ForceMode.Impulse);

        StartCoroutine(ReplaceGem());
    }
    IEnumerator ReplaceGem()
    {
        yield return new WaitForSecondsRealtime(0.75f);
        Destroy(this.gameObject);
    }
}
