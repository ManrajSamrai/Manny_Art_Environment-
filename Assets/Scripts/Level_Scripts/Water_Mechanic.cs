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
// Date last modified: [21/07/23]
// Last modified by: [Veronica]
//
// -----------------------------------------------------------------------------
using LostRealms.Level;
using System.Collections;
using System.Drawing;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UIElements;
using UnityEngine.WSA;

public class Water_Mechanic : Switchable_Base   
{
    public enum HighOrLow
    {
        LowToHigh,
        HighToLow,
        Both
    }
    public HighOrLow onSelect;
    [SerializeField, Range(0, 1)] float _speedDecrease;
    [SerializeField, Range(0, 50)] private float _highTargetSize;
    [SerializeField, Range(0,50)] private float _midTargetSize;
    [SerializeField, Range(0, 50)] private float _speedRate = 2f;
    [SerializeField] private Transform _respawnPoint;
    private float _originHeight;

    private bool _isDecreasing = false;
    private bool _isIncreasing = false; 
    private bool _isActivated = true;    
    Rigidbody_Player_Controller playerMovement;
    private Coroutine _sizeCoroutine;
    [SerializeField] private float lowY;
    private Vector3 OriginPos;



    public void Start()
    {
        _originHeight = transform.localScale.y/2;
        OriginPos = transform.position/2;
    }


    public override void Switch(object switcher, int pathIndex = 0, bool enabled = true)
    {
        
        _sizeCoroutine = StartCoroutine(SizeControl(enabled, pathIndex));
    }
    private IEnumerator SizeControl(bool increasing, int currentIndex)
    {
        float elapsed = 0f;
        float duration = Mathf.Abs(_highTargetSize - lowY) / (_speedRate / 5f);
        Vector3 scale = transform.localScale;
        _isActivated = true;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            if (!_isActivated) yield break;
            switch (onSelect) {
                case HighOrLow.LowToHigh:

                    if (increasing && currentIndex == 0)
                    {   //bottom to top
                        
                        _isIncreasing = true;
                        _isDecreasing = false;
                        float newY = Mathf.Lerp(lowY, _midTargetSize, elapsed / duration);
                        scale.y = newY;
                        transform.localScale = Vector3.MoveTowards(transform.localScale, scale, 2);
                    }
                    else
                    {

                        _isIncreasing = false;
                        _isDecreasing = true;
                        float newY = Mathf.Lerp(_midTargetSize, _highTargetSize, elapsed / duration);
                        scale.y = newY;
                        transform.localScale = Vector3.MoveTowards(transform.localScale, scale, 2);
                    }

                    break;

                case HighOrLow.HighToLow:

                    if (increasing && currentIndex == 0)
                    {
                        _isIncreasing = false;
                        _isDecreasing = true;
                        float newY = Mathf.Lerp(_highTargetSize, _midTargetSize, elapsed / duration);
                        scale.y = newY;
                        transform.localScale = Vector3.MoveTowards(transform.localScale, scale, 2);
                    }
                    else
                    {
                        _isIncreasing = false;
                        _isDecreasing = true;
                        float newY = Mathf.Lerp(_midTargetSize, lowY, elapsed / duration);
                        scale.y = newY;
                        transform.localScale = Vector3.MoveTowards(transform.localScale, scale, 2);
                    }
                    break;


            }

            transform.position = new Vector3(transform.position.x, transform.localScale.y / 2, transform.position.z);
            yield return null;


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
    private void OnTriggerStay(Collider other)
    {
        if (!other.gameObject.CompareTag("Player")) { return; }
        playerMovement = other.gameObject.GetComponent<Rigidbody_Player_Controller>();

        if (Mathf.Abs(playerMovement.transform.position.y - transform.localScale.y) >= 1)
        {
            //ResetWater();
            playerMovement.Respawn(_respawnPoint.position, 1f);
        }
    }

    //private void ResetWater()
    //{
    //    if(_isActivated)
    //    {
    //        Debug.Log("AAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAA");
    //        transform.localScale = new Vector3(transform.localScale.x,_originHeight,transform.localScale.z);
    //        _isDecreasing = false;
    //        _isIncreasing = false;
    //        _isActivated = false;
    //    }
         
    //}
}
