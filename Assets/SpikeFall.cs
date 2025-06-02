// -----------------------------------------------------------------------------
// File: [SpikeFalls]
// Author: [Veronica]
// Contributors: [Veronica...]
// Created: [29/05/23]
// Description: [Detects when the player is in range of icespike shakes for 1s falls deals damage]
// 
// Unity Version: [6000.0.37f1]
// Project: [Lost Realms]
// 
// Date last modified: [29/05/23]
// Last modified by: [Veronica]
//
// -----------------------------------------------------------------------------

using System.Collections;
using UnityEngine;

public class SpikeFall : MonoBehaviour
{
    //DETECTION
    [SerializeField] private LayerMask playerLayer;
    [SerializeField] private float detectionDistance = 5f;

    //FALLING 
    [SerializeField] private float fallSpeed = 5f;

    //SHAKE
    private Vector3 startPos;
    private float shakeTimer;
    [SerializeField] private float shakeDuration = 1f;
    [SerializeField] private AnimationCurve curve;
    private float stregnth;

    private Rigidbody rb;
    private RaycastHit hit;
    private bool isFalling = false;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        startPos = transform.localPosition;

    }
    private void Start()
    {
        rb.isKinematic = true;
    }
    private void Update()
    {
        if (!isFalling)
        {
            //if (Physics.Raycast(transform.position, Vector3.down, out RaycastHit hit, detectionDistance, playerLayer))
            if (Input.GetMouseButtonDown(0)) //TEMP
            {
                isFalling = true;

                StartCoroutine(Shaking());
                StartCoroutine(FallAfterDelay());

            }
        }
    }
    private IEnumerator FallAfterDelay()
    {
        //yield return new WaitForSeconds(delayFall);
        rb.isKinematic = false;
        rb.linearVelocity = Vector3.down * fallSpeed;
        yield return null;
    }

    private IEnumerator Shaking()
    {

        while (shakeTimer < shakeDuration)
        {
            shakeTimer += Time.deltaTime;
            stregnth = curve.Evaluate(shakeTimer / shakeDuration);
            transform.localPosition = startPos + Random.insideUnitSphere * stregnth;
            yield return null;
        }

        transform.localPosition = startPos;
    }


    private void OnDrawGizmos()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawRay(transform.position, Vector3.down * detectionDistance);
    }
}

