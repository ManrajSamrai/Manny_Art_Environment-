using System;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Animations;

[RequireComponent(typeof(CharacterController))]

public class Player_Controller : MonoBehaviour
{
    // -----------------------------------------------------------------------------
    // File: [Player_Controller]
    // Author: [Ethan Cherrington]
    // Contributors: [Ethan Cherrington, George Barrett]
    // Created:  [02/06/25]
    // Description: [Super basic player movement for testing other gameplay mechanics.]
    // 
    // Unity Version: [6000.0.37f1]
    // Project: [Lost Realms]
    // 
    // Date last modified: [06/06/25]
    // Last modified by: [Ethan Cherrington]
    //
    // -----------------------------------------------------------------------------

    private float _currentSpeed;
    public float _movementSpeed = 5f;
    public float _turnSpeed = 2160f;

    public float accelerationFactor = 7f;
    public float decelerationFactor = 7f;

    private InputSystem_Actions _playerInputActions;
    private Vector3 _input;
    private CharacterController _characterController;

    private Transform _cameraObj;
    private float _cameraRotation;

    //Animation Variables
    bool _isPlayerMoving;


    private void Awake()
    {

        _playerInputActions = new InputSystem_Actions();

        _characterController = GetComponent<CharacterController>();

        GetCamera();

    }

    private void OnEnable()
    {

        _playerInputActions.Player.Enable();

    }

    private void OnDisable()
    {

        _playerInputActions.Player.Disable();

    }

    private void Update()
    {

        GatherInput();

        Look();

        CalculateSpeed();

        Move();

        UpdateCameraRotation();

        CastRays();

        Animations();

    }

    private void GetCamera()
    {

        _cameraObj = GameObject.FindGameObjectWithTag("MainCamera").GetComponent<Transform>();

    }

    private void UpdateCameraRotation()
    {

        _cameraRotation = _cameraObj.rotation.eulerAngles.y;

    }

    private void GatherInput()
    {

        Vector2 input = _playerInputActions.Player.Move.ReadValue<Vector2>();
        _input = new Vector3(input.x, 0, input.y);

    }

    private void Move()
    {

        if (_input == Vector3.zero)
        {

            return;

        }

        Matrix4x4 isometricMatrix = Matrix4x4.Rotate(Quaternion.Euler(0, _cameraRotation + 45, 0));
        Vector3 moveDirection = isometricMatrix.MultiplyPoint3x4(_input).normalized;

        _characterController.Move(moveDirection * _currentSpeed * Time.deltaTime);

    }

    private void CalculateSpeed()
    {

        if (_input == Vector3.zero && _currentSpeed > 0)
        {

            _currentSpeed -= decelerationFactor * Time.deltaTime;

        }
        else if (_input != Vector3.zero && _currentSpeed < _movementSpeed)
        {

            _currentSpeed += accelerationFactor * Time.deltaTime;

        }

        _currentSpeed = Mathf.Clamp(_currentSpeed, 0, _movementSpeed);

    }

    private void Look()
    {

        if (-_input == Vector3.zero)
        {

            return;

        }

        Matrix4x4 isometricMatrix = Matrix4x4.Rotate(Quaternion.Euler(0, _cameraRotation + 45, 0));
        Vector3 lookDirection = isometricMatrix.MultiplyPoint3x4(_input);

        Quaternion targetRotation = Quaternion.LookRotation(lookDirection, Vector3.up);
        transform.rotation = Quaternion.RotateTowards(transform.rotation, targetRotation, _turnSpeed * Time.deltaTime);

    }

    private void Animations() // This is for when we want player movement animations in future.
    {

        if (_input != Vector3.zero)
        {

            _isPlayerMoving = true;
        //    Debug.Log("Player is moving");

        }
        else
        {

            _isPlayerMoving = false;
        //    Debug.Log("Player is not moving");

        }

    }

    private void CastRays() // This is for if we want to change animations/ Behaviours based on the kind of ground under the player via tags.
    {

        Vector3 down = transform.TransformDirection(Vector3.down);

        Ray downwardsRay = new Ray(transform.position, down);
        RaycastHit hitDown;

        if (Physics.Raycast(downwardsRay, out hitDown, 1.5f))
        {

            string groundUnderPlayer = hitDown.collider.tag;

        //    Debug.Log("The ground beneath the player is " + groundUnderPlayer);

        }

    }

}
