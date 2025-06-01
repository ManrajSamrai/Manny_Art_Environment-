using UnityEngine;

public class CameraMovementScript : MonoBehaviour
{
    // -----------------------------------------------------------------------------
    // File: [CameraMovementScript]
    // Author: [George Barrett]
    // Contributors: [George Barrett]
    // Created: [30/05/25]
    // Description: [Simple Camera controller to move camera perspective]
    // 
    // Unity Version: [6000.0.37f1]
    // Project: [Lost Realms]
    // 
    // Date last modified: [01/06/25]
    // Last modified by: [George Barrett]
    //
    // -----------------------------------------------------------------------------

    [SerializeField]
    private Transform _target;

    private float _rotSpeed = 200f;
    private float _distance = 5f;

    private Vector3 _input;
    private float _yaw;
    private float _pitch;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        GetInputs();
        UpdatePosition();
    }

    private void GetInputs()
    {

        _input = new Vector3(Input.GetAxisRaw("RightStickHorizontal"), Input.GetAxisRaw("RightStickVertical"), 0);

    }

    private void UpdatePosition()
    {

        _yaw += _input.x * _rotSpeed * Time.deltaTime;
        _pitch -= _input.y * _rotSpeed * Time.deltaTime;

        Debug.Log(_input);
        Quaternion rotation = Quaternion.Euler(_pitch, _yaw, 0);
        Vector3 _offset = rotation * new Vector3(0, 0, -_distance);
        transform.position = _target.position + _offset;
        transform.LookAt(_target);

    }
}
