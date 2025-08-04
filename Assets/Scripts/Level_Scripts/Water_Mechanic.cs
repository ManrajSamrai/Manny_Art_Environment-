// -----------------------------------------------------------------------------
// File: [Water_Mechanic]
// Author: [Veronica]
// Contributors: [Veronica, Jake Finney]
// Created: [24/06/25]
// Description: [While in shallow water it slows you down but if the water gets high enough instant death]
// 
// Unity Version: [6000.0.37f1]
// Project: [Lost Realms]
// 
// Date last modified: [04/08/23]
// Last modified by: [Jake Finney]
// Note: Added water droplet VFX to Koa for when they exit shallow water.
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

    private bool _isDecreasing = false;
    private bool _isIncreasing = false; 
    private bool _isActivated = true;    
    Rigidbody_Player_Controller playerMovement;
    private Coroutine _sizeCoroutine;
    [SerializeField] private float lowY;
    private Coroutine _dropletCoroutine;


    public void Start()
    {
    }
    //public override void Switch(object switcher, bool enabled = true)
    //{
    //    //base.Switch(switcher, enabled);
    //    if (_sizeCoroutine != null) 
    //    {
    //        StopCoroutine(_sizeCoroutine);
    //    }

    //    _sizeCoroutine = StartCoroutine(SizeControl(enabled));
    //}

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
            //elapsed += Time.deltaTime;
            //if (increasing)
            //{   //bottom to top        
            //    _isIncreasing = true;
            //    _isDecreasing = false;
            //    float newY = Mathf.Lerp(lowY, _highTargetSize, elapsed / duration);
            //    scale.y = newY;
            //    transform.localScale = Vector3.MoveTowards(transform.localScale, scale,2);
            //}
            //else
            //{   //top to bottom
            //    _isIncreasing = false;
            //    _isDecreasing = true;
            //    float newY = Mathf.Lerp(_highTargetSize, lowY, elapsed / duration);
            //    scale.y = newY;
            //    transform.localScale = Vector3.MoveTowards(transform.localScale, scale, 2);
            //}//help

        }
        
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.gameObject.CompareTag("Player")) { return; }
        playerMovement = other.gameObject.GetComponent<Rigidbody_Player_Controller>();
        playerMovement.ResetMovementSpeed();
        playerMovement.MovementSpeed *= _speedDecrease;
        
        if (_dropletCoroutine != null) {
            StopCoroutine(_dropletCoroutine);
        }
        if (playerMovement.WaterDropletVFX != null) playerMovement.WaterDropletVFX.Stop();
    }
    private void OnTriggerStay(Collider other)
    {
        if (!other.gameObject.CompareTag("Player")) { return; }
        playerMovement = other.gameObject.GetComponent<Rigidbody_Player_Controller>();

        if (Mathf.Abs(playerMovement.transform.position.y - transform.localScale.y) >= 1)
        {
            playerMovement.Respawn(_respawnPoint.position, 1f);
            Debug.Log("GG");
        }
    }
    private void OnTriggerExit(Collider other)
    {
        if (!other.gameObject.CompareTag("Player")) { return; }
        playerMovement = other.gameObject.GetComponent<Rigidbody_Player_Controller>();

        playerMovement.ResetMovementSpeed();

        if (_dropletCoroutine != null) StopCoroutine(_dropletCoroutine);
        _dropletCoroutine = StartCoroutine(HandleDropletVFX(playerMovement));
    }

    private IEnumerator HandleDropletVFX(Rigidbody_Player_Controller player) {
        if (player.WaterDropletVFX == null) yield break;
        player.WaterDropletVFX.Play();
        yield return new WaitForSeconds(2f);
        player.WaterDropletVFX.Stop();
    }

}
