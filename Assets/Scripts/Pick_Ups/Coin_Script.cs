using FMODUnity;
using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using static UnityEngine.Rendering.DebugUI;

// -----------------------------------------------------------------------------
// File: [Coin_Script]
// Author: [Ethan Cherrington]
// Contributors: [Ethan Cherrington, Alex Costin, Jaedon D]
// Created: [27/06/25]
// Description: [Responsible for coins idling and pick up juice]
// 
// Unity Version: [6000.0.37f1]
// Project: [Lost Realms]
// 
// Date last modified: [26/07/25]
// Last modified by: [Alex Costin]
//
// Contribution: [Alex Costin did sfx]
// Contribution: [Jaedon made did UI]
// -----------------------------------------------------------------------------
public class Coin_Script : MonoBehaviour
{


    // Coin Value
    [SerializeField] public CoinInfo _coinInfo;             // Added by Jaedon for testing purposes
    public bool canBeCollected = true;

    // Coin Manager Variables
    Coin_Manager _coinManager;
    Coin_Holder _coinHolderScript;
    Transform _coinHolder;

    // Coin Spinning speed
    private float _rotationSpeed = 100f;

    // Coin bobbing speed + positions
    private Transform _target;
    private float _bobSpeed;
    private float _bobDistance;
    private float _bobTime = 0.75f;
    private Vector3 _velocity = Vector3.zero;
    private Vector3 _targetStartPosition;

    Rigidbody _rb;
    SphereCollider _collider;

    // sfx
    StudioEventEmitter _coinSound;

    // Raycast variables
    LayerMask _layerMask;
    Transform _raycastHitTransform;
    float _targetDistanceToGround = 1f;



        
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

        CheckIfChild();

        _coinHolderScript = GetComponentInParent<Coin_Holder>();

        GameObject coinManager = GameObject.FindGameObjectWithTag("Coin Manager");
        _coinManager = coinManager.GetComponent<Coin_Manager>();

        _layerMask = LayerMask.GetMask("Default");
        AllignCoinsToGrid();

        _rb = GetComponent<Rigidbody>();
        _collider = GetComponent<SphereCollider>();
        _coinInfo = GetComponent<Coin_Script>()._coinInfo;                       // Added by Jaedon for testing purposes

        _bobDistance = 0.25f;
        FlipBobbingOffset();

        _coinSound = GetComponent<StudioEventEmitter>();

    }

    // Update is called once per frame
    void Update()
    {

        RotateCoin();
        BobCoin();
        Debug.DrawRay(transform.position, transform.TransformDirection(Vector3.left) * 100f, Color.yellow);

    }

    void CheckIfChild() // This check exists so if a designer forgets to put the coin under the Coin Holder, it's done here.
    {

        if (transform.parent == null)
        {

            GameObject coinHolder = GameObject.FindGameObjectWithTag("Coin Holder");
            _coinHolder = coinHolder.GetComponent<Transform>();

            gameObject.transform.parent = _coinHolder;

        }
        else
        {

        }

    }

    private void RotateCoin()
    {

        transform.Rotate(Vector3.right * _rotationSpeed * Time.deltaTime);

    }

    private void BobCoin()
    {

        Vector3 _targetPosition = _targetStartPosition;

        transform.position = Vector3.SmoothDamp(transform.position, _targetPosition, ref _velocity, _bobTime);

        if (Mathf.Abs(this.transform.position.y - _targetPosition.y) < 0.1f)
        {

            FlipBobbingOffset();

        }

    }

    void FlipBobbingOffset()
    {

        if (_bobDistance > 0.1)
        {

            _bobDistance = -0.18f;
            _targetStartPosition = new Vector3(this.transform.position.x, this.transform.position.y + _bobDistance, this.transform.position.z);

        }
        else
        {

            _bobDistance = 0.18f;
            _targetStartPosition = new Vector3(this.transform.position.x, this.transform.position.y + _bobDistance, this.transform.position.z);

        }

    }

    private void OnTriggerEnter(Collider collision)
    {
        
        if (collision.gameObject.CompareTag("Player"))
        {

            CoinCollected();

        }

    }

    private void CoinCollected()
    {

        PlayCoinSound();
        _collider.enabled = false;
        _rb.useGravity = true;
        _rotationSpeed = 800f;
        _rb.AddForce(0f, 7.5f, 0f, ForceMode.Impulse);
        _coinHolderScript.CoinCollected();

        StartCoroutine(DestroyCoin());


    }

    IEnumerator DestroyCoin()
    {
        yield return new WaitForSecondsRealtime(0.75f);
        Destroy(this.gameObject);
    }

    void AllignCoinsToGrid()
    {
        RaycastHit hit;
        if (Physics.Raycast(transform.position, transform.TransformDirection(Vector3.left), out hit, 7.5f, _layerMask))
        {

            _raycastHitTransform = hit.transform;
            transform.position = new Vector3 (_raycastHitTransform.position.x, _raycastHitTransform.position.y + _targetDistanceToGround, _raycastHitTransform.position.z);

        }
        else
        {

        }



    }

    // null check for coin collection
    private void PlayCoinSound()
    {
        if (_coinSound == null){ return; }
        _coinSound.Play();

    }



}
