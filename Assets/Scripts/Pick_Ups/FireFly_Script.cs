using FMODUnity;
using System.Collections;
using UnityEngine;
public class FireFly_Script : MonoBehaviour
{
    // -----------------------------------------------------------------------------
    // File: [FireFly_Script]
    // Author: [Ethan Cherrington]
<<<<<<< HEAD
    // Contributors: [Ethan Cherrington]
=======
    // Contributors: [Ethan Cherrington, Alex Costin] 
>>>>>>> Production
    // Created: [16/07/25]
    // Description: [Controls behaviour for the Fireflies(apparently) floating around and being picked up.]
    // 
    // Unity Version: [6000.0.37f1]
    // Project: [Lost Realms]
    // 
    // Date last modified: [16/07/25]
    // Last modified by: [Ethan Cherrington]
    //
    // -----------------------------------------------------------------------------

    // Coin Manager Variables
    Coin_Manager _coinManager;
    Coin_Holder _coinHolderScript;
    Transform _coinHolder;

    // FireFly Spinning speed
    private float _rotationSpeed = 100f;

    // FireFly bobbing speed + positions
    private Transform _target;
    private float _bobSpeed;
    private float _bobDistance;
    private float _bobTime = 0.75f;
    private Vector3 _velocity = Vector3.zero;
    private Vector3 _targetStartPosition;

    Rigidbody _rb;
    SphereCollider _collider;
    // StudioEventEmitter _coinSound; Needs to be changed to FireFly sound.

    // Raycast variables
    LayerMask _layerMask;
    Transform _raycastHitTransform;
    float _targetDistanceToGround = 1f;

<<<<<<< HEAD
=======

    // sfx variable
    StudioEventEmitter _fireFlySound;

>>>>>>> Production

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

        CheckIfChild();

        _coinHolderScript = GetComponentInParent<Coin_Holder>();

        GameObject coinManager = GameObject.FindGameObjectWithTag("Coin Manager");
        _coinManager = coinManager.GetComponent<Coin_Manager>();

        _layerMask = LayerMask.GetMask("Default");
        AllignFireFlysToGrid();

        _rb = GetComponent<Rigidbody>();
        _collider = GetComponent<SphereCollider>();

        _bobDistance = 0.25f;
        FlipBobbingOffset();

<<<<<<< HEAD
        //_coinSound = GetComponent<StudioEventEmitter>(); Needs to be changed to FireFly sound.
=======
        _fireFlySound = GetComponent<StudioEventEmitter>();
>>>>>>> Production

    }

    // Update is called once per frame
    void Update()
    {

        RotateFireFly();
        BobFireFly();
        Debug.DrawRay(transform.position, transform.TransformDirection(Vector3.left) * 100f, Color.yellow);

    }

    void CheckIfChild() // This check exists so if a designer forgets to put the FireFly under the Coin Holder, it's done here.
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

    private void RotateFireFly()
    {

        transform.Rotate(Vector3.right * _rotationSpeed * Time.deltaTime);

    }

    private void BobFireFly()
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

            FireFlyCollected();

        }

    }

    private void FireFlyCollected()
    {

        //_coinSound.Play(); Needs to be changed to FireFly sound.
        _collider.enabled = false;
        _rb.useGravity = true;
        _rotationSpeed = 800f;
        _rb.AddForce(0f, 7.5f, 0f, ForceMode.Impulse);
        _coinHolderScript.FireFlyCollected();

        StartCoroutine(DestroyFireFly());

    }

    IEnumerator DestroyFireFly()
    {
        yield return new WaitForSecondsRealtime(0.75f);
        Destroy(this.gameObject);
    }

    void AllignFireFlysToGrid()
    {
        RaycastHit hit;
        if (Physics.Raycast(transform.position, transform.TransformDirection(Vector3.left), out hit, 7.5f, _layerMask))
        {

            _raycastHitTransform = hit.transform;
            transform.position = new Vector3(_raycastHitTransform.position.x, _raycastHitTransform.position.y + _targetDistanceToGround, _raycastHitTransform.position.z);

        }
        else
        {

        }

    }

<<<<<<< HEAD
=======

    // null check for Firefly collection
    private void PlayFireFlySound()
    {
        if (_fireFlySound == null) { return; }

        _fireFlySound.Play();


    }

>>>>>>> Production
}
