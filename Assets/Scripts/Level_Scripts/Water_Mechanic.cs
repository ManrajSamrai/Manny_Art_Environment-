using System.Collections;
using UnityEngine;

public class Water_Mechanic : MonoBehaviour
{
    Rigidbody_Player_Controller playerMovement;
    private float _originSpeed;
    [SerializeField, Range(0, 1)] float _speedDecrease;
    private BoxCollider _boxCollider;
    [SerializeField] private float targetSize;
    [SerializeField] private float _increaseRate = 2f;
    void Start()
    {
        _boxCollider = GetComponent<BoxCollider>();
    }
    void Update()
    {
        StartCoroutine(IncreaseColliderSize());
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
