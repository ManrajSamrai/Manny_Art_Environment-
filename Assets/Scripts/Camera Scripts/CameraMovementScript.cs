using UnityEngine;
<<<<<<< HEAD
=======
using UnityEngine.InputSystem;

>>>>>>> origin/Production
public class CameraMovementScript : MonoBehaviour
{
    // -----------------------------------------------------------------------------
    // File: [CameraMovementScript]
    // Author: [George Barrett]
    // Contributors: [George Barrett, Ethan Cherrington]
    // Created: [30/05/25]
    // Description: [Simple Camera controller to move camera perspective]
    //
    // Unity Version: [6000.0.37f1]
    // Project: [Lost Realms]
    //
    // Date last modified: [018/06/25]
    // Last modified by: [Ethan Cherrington]
    //
    // -----------------------------------------------------------------------------
    [SerializeField]
    private Transform _target;
    public float _rotSpeed = 200f;
    public float _distance = 5f;
<<<<<<< HEAD
    private Vector3 _input;
=======

    private Vector2 _input;
>>>>>>> origin/Production
    public float _yaw;
    public float _pitch;
    // Limited camera pitch
    [SerializeField]
    private float _minYAngle = -7.5f;
    [SerializeField]
    private float _maxYAngle = 7.5f;
<<<<<<< HEAD
    //Limited camera zoom
    [SerializeField]
    private float _minCameraDistance = 4f;
    [SerializeField]
    private float _maxCameraDistance = 8f;
    float leftTrigger;
    float rightTrigger;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
=======

    private InputAction _lookAction;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _lookAction = InputSystem.actions.FindAction("Look");
>>>>>>> origin/Production
    }
    // Update is called once per frame
    void Update()
    {
        GetInputs();
        UpdatePosition();
        CameraZoom();
    }
    private void GetInputs()
    {
<<<<<<< HEAD
        _input = new Vector3(Input.GetAxisRaw("RightStickHorizontal"), Input.GetAxisRaw("RightStickVertical"), 0);
=======

        //_input = new Vector3(Input.GetAxisRaw("RightStickHorizontal"), Input.GetAxisRaw("RightStickVertical"), 0);
        _input = _lookAction.ReadValue<Vector2>();
>>>>>>> origin/Production
    }
    private void UpdatePosition()
    {
        _yaw += _input.x * _rotSpeed * Time.deltaTime;
        _pitch -= _input.y * (_rotSpeed * 0.20f) * Time.deltaTime; // Limits the rotation speed on the Y axis to 20% of _rotSpeed
        Quaternion rotation = Quaternion.Euler(_pitch, _yaw, 0);
        _pitch = Mathf.Clamp(_pitch, _minYAngle, _maxYAngle); // Applies the min and max angle to the camera's pitch.
        Vector3 _offset = rotation * new Vector3(0, 0, -_distance);
        transform.position = _target.position + _offset;
        transform.LookAt(_target);
    }
    private void CameraZoom()
    {
        if (Input.GetKey(KeyCode.Joystick1Button4))
        {
            _distance -= 15f * Time.deltaTime;
        }
        if (Input.GetKey(KeyCode.Joystick1Button5))
        {
            _distance += 15f * Time.deltaTime;
        }
        _distance = Mathf.Clamp(_distance, _minCameraDistance, _maxCameraDistance);
    }
}