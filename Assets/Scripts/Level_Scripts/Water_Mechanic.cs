// -----------------------------------------------------------------------------
// File: [Water_Mechanic]
// Author: [Veronica]
// Contributors: [Veronica]
// Created: [24/06/25]
// Description: [While in shallow water it slows you down but if the water gets high enough instant death]
// 
// Unity Version: [6000.0.37f1]
// Project: [Lost Realms]
// 
// Date last modified: [07/07/23]
// Last modified by: [Veronica]
//
// -----------------------------------------------------------------------------
using System.Collections;
using UnityEngine;
using UnityEngine.UIElements;

public class Water_Mechanic : MonoBehaviour
{
    public enum WaterMovementSelector
    {
        HighLow,
        LowHigh,
        HighMidLow,
        LowMidHigh
    }
    [SerializeField] public WaterMovementSelector onSelect;
    [SerializeField, Range(0, 1)] float _speedDecrease;
    [SerializeField] private float _highTargetSize;
    [SerializeField] private float _lowTargetSize;
    [SerializeField] private float _speedRate = 2f;
    [SerializeField] private float _deathHeight = 50f;
    [SerializeField] private Transform respawnPoint;

    private bool _isIncreasing = true; //false
    Rigidbody_Player_Controller playerMovement; 

    //NEED TRIGGER TO ACTIVATE 
    private void Update()
    {
        if (_isIncreasing) //!
        {
            StartCoroutine(IncreaseSize());
            _isIncreasing = true;
        }
        if (transform.position.y > _deathHeight)
        {

            playerMovement.Respawn(respawnPoint.position, 1f);
            Debug.Log("GG");
        }

        switch (onSelect)
        {
            case WaterMovementSelector.HighLow:


                break;
            case WaterMovementSelector.HighMidLow:


                break;
            case WaterMovementSelector.LowHigh:


                break;
            case WaterMovementSelector.LowMidHigh:


                break;
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.gameObject.CompareTag("Player")) { return; }
        playerMovement = other.gameObject.GetComponent<Rigidbody_Player_Controller>();
        playerMovement.ResetMovementSpeed();
        playerMovement.MovementSpeed *= _speedDecrease;
    }

    private void OnTriggerExit(Collider other)
    {
        if (!other.gameObject.CompareTag("Player")) { return; }
        playerMovement = other.gameObject.GetComponent<Rigidbody_Player_Controller>();

        playerMovement.ResetMovementSpeed();
    }
    private IEnumerator IncreaseSize()
    {
        while (transform.position.y < _highTargetSize)
        {
            float delta = (_speedRate / 5) * Time.deltaTime;
            float oldYSize = transform.position.y + delta;
            float newYSize = Mathf.Min(oldYSize, _highTargetSize);

            transform.localScale = new Vector3(transform.localScale.x, newYSize, transform.localScale.z);
            transform.position = new Vector3(transform.position.x,oldYSize /2 , transform.position.z);
            transform.position = new Vector3(transform.position.x,newYSize , transform.position.z);
            yield return new WaitForSeconds(2f);
        }
    }
    private IEnumerator DecreseSize()
    {
        while (transform.position.y > _lowTargetSize)
        {
            float delta = (_speedRate / 5) * Time.deltaTime;
            float oldYSize = transform.position.y + delta;
            float newYSize = Mathf.Min(oldYSize, _highTargetSize);

            transform.localScale = new Vector3(transform.localScale.x, newYSize, transform.localScale.z);
            transform.position = new Vector3(transform.position.x, oldYSize / 2, transform.position.z);
            transform.position = new Vector3(transform.position.x, newYSize, transform.position.z);
            yield return new WaitForSeconds(2f);
        }
    }

   
}
