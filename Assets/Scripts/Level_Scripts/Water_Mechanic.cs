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
    private bool _isIncreasing = true;
    [SerializeField] private float _deathHeight = 50f;
    private void Awake()
    {
        _boxCollider = GetComponent<BoxCollider>();
    }
    //NEED TRIGGER TO ACTIVATE 
    private void Update()
    {
        if (_isIncreasing)
        {
            StartCoroutine(IncreaseColliderSize());
            _isIncreasing = true;
        }
        if (_boxCollider.size.y > _deathHeight)
        {
            //Respawn();
            //Debug.Log("GG");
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

    private IEnumerator IncreaseColliderSize()
    {
        while (_boxCollider.size.y < targetSize)
        {
            float newYSize = _boxCollider.size.y + (_increaseRate/5 * Time.deltaTime);
            newYSize = Mathf.Min(newYSize, targetSize);
            _boxCollider.size = new Vector3(_boxCollider.size.x, newYSize, _boxCollider.size.z);
            yield return null;
        }
    }
}
