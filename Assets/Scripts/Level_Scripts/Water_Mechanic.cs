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
// Date last modified: [30/06/23]
// Last modified by: [Veronica]
//
// -----------------------------------------------------------------------------
using System.Collections;
using UnityEngine;

public class Water_Mechanic : MonoBehaviour
{
    Rigidbody_Player_Controller playerMovement; //Movement slow and respawn 
    private float _originSpeed;
    [SerializeField, Range(0, 1)] float _speedDecrease;
    private BoxCollider _boxCollider;
    [SerializeField] private float targetSize;
    [SerializeField] private float _increaseRate = 2f;
    private bool _isIncreasing = true; //false
    [SerializeField] private float _deathHeight = 50f;
    [SerializeField] private Transform respawnPoint;

    private void Awake()
    {
        _boxCollider = GetComponent<BoxCollider>();
    }
    //NEED TRIGGER TO ACTIVATE 
    private void Update()
    {
        if (_isIncreasing) //!
        {
            StartCoroutine(IncreaseColliderSize());
            _isIncreasing = true;
        }
        if (_boxCollider.size.y > _deathHeight)
        {
            //Respawn();
            //playerMovement.Respawn();
            //if (!gameObject.CompareTag("Player")) { return; }
            playerMovement.Respawn(respawnPoint.position, 1f);
            Debug.Log("GG");
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.gameObject.CompareTag("Player")) { return; }
        playerMovement = other.gameObject.GetComponent<Rigidbody_Player_Controller>();
        _originSpeed = playerMovement.MovementSpeed;
        playerMovement.MovementSpeed *= _speedDecrease;
    }

    private void OnTriggerExit(Collider other)
    {
        if (!other.gameObject.CompareTag("Player")) { return; }
        playerMovement = other.gameObject.GetComponent<Rigidbody_Player_Controller>();

        playerMovement.MovementSpeed = _originSpeed;
    }

    //private IEnumerator IncreaseColliderSize()
    //{
    //    while (_boxCollider.size.y < targetSize)
    //    {
    //        float newYSize = _boxCollider.size.y + (_increaseRate/5 * Time.deltaTime);
    //        newYSize = Mathf.Min(newYSize, targetSize);
    //        _boxCollider.size = new Vector3(_boxCollider.size.x, newYSize , _boxCollider.size.z);
    //        _boxCollider.center = Vector3.up * (_boxCollider.size.y / 2);
    //        yield return null;
    //    }
    //}

    private IEnumerator IncreaseColliderSize()
    {
        while (_boxCollider.size.y < targetSize)
        {
            float delta = (_increaseRate / 5) * Time.deltaTime;
            float newYSize = _boxCollider.size.y + delta;
            newYSize = Mathf.Min(newYSize, targetSize);

            // Update BoxCollider size and center
            _boxCollider.size = new Vector3(_boxCollider.size.x, newYSize, _boxCollider.size.z);
            _boxCollider.center = Vector3.up * (newYSize / 2);

            // Update the GameObject's visual scale (localScale)
                transform.localScale = new Vector3(
                transform.localScale.x,
                newYSize, // Match height with collider
                transform.localScale.z
            );

            yield return new WaitForSeconds(2f);
        }
    }
}
