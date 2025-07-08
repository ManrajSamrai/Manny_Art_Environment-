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
using System.Drawing;
using Unity.VisualScripting;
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
    [SerializeField, Range(0, 50)] private float _highTargetSize;
    [SerializeField, Range(0, 50)] private float _lowTargetSize;
    [SerializeField, Range(0, 50)] private float _speedRate = 2f;
    [SerializeField, Range(0, 50)] private float _deathHeight = 50f;
    [SerializeField, Range(0,50)] private float midHeight;
    [SerializeField] private Transform respawnPoint;

    private bool _isIncreasing = true; //false
    Rigidbody_Player_Controller playerMovement; 

    //NEED TRIGGER TO ACTIVATE 
    private void Update()
    {

        if (_isIncreasing) 
        {
            _isIncreasing = true;
            switch (onSelect)
            {
                case WaterMovementSelector.HighLow:


                    break;
                case WaterMovementSelector.HighMidLow:


                    break;
                case WaterMovementSelector.LowHigh:
                        StartCoroutine(IncreaseSize());
                        

                    break;
                case WaterMovementSelector.LowMidHigh:


                    break;
            }
            if (transform.localScale.y > _deathHeight)
            {
                if (!gameObject.CompareTag("Player")) { return; }

                playerMovement.Respawn(respawnPoint.position, 1f);
                Debug.Log("GG");
            }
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
    //private IEnumerator IncreaseSize()
    //{
    //    while (transform.position.y < _highTargetSize)
    //    {
    //        float delta = (_speedRate/5) * Time.deltaTime;
    //        float rate = transform.position.y + delta;
    //        float newYSize = 

    //        transform.localScale = new Vector3(transform.localScale.x, newYSize, transform.localScale.z);
    //        transform.position = new Vector3(transform.position.y /2 , transform.position.z);
    //        yield return new WaitForSeconds(2f);
    //    }
    //}
    private IEnumerator IncreaseSize()
    {
        float initialY = transform.localScale.y;
        float targetY = _highTargetSize;
        float elapsed = 0f;
        float duration = Mathf.Abs(targetY - initialY) / (_speedRate / 5f);

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float newY = Mathf.Lerp(initialY, targetY, elapsed / duration);
            Vector3 scale = transform.localScale;
            scale.y = newY;
            transform.localScale = scale;
            transform.position = new Vector3(transform.position.x, transform.localScale.y/2, transform.position.z);

            yield return null;
        }

        Vector3 finalScale = transform.localScale;
        finalScale.y = targetY;
        transform.localScale = finalScale;
        

    }
    //private IEnumerator DecreseSize()
    //{
    //    while (transform.position.y > _lowTargetSize)
    //    {
    //        float delta = (_speedRate / 5) * Time.deltaTime;
    //        float oldYSize = transform.position.y + delta;
    //        float newYSize = Mathf.Min(oldYSize, _highTargetSize);

    //        transform.localScale = new Vector3(transform.localScale.x, newYSize, transform.localScale.z);
    //        transform.position = new Vector3(transform.position.x, oldYSize / 2, transform.position.z);
    //        transform.position = new Vector3(transform.position.x, newYSize, transform.position.z);
    //        yield return new WaitForSeconds(2f);
    //    }
    //}


}
