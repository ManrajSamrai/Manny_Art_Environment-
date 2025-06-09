// -----------------------------------------------------------------------------
// File: [Rigidbody_Player_Controller]
// Author: [Jake Finney]
// Contributors: [Jake Finney]
// Created: [09/06/2025]
// Description: [Basic rigidbody player controller]
// 
// Unity Version: [6000.0.50f1]
// Project: [Lost Realms]
// 
// Date last modified: [09/06/2025]
// Last modified by: [Jake Finney]
//
// -----------------------------------------------------------------------------
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody))]
public class Rigidbody_Player_Controller : MonoBehaviour
{
    public float MovementSpeed = 10f;
    public float StaticDrag = 10f;
    public float MovingDrag = 0.1f;
    public float Gravity = 9.62f;

    [SerializeField] private float _movementForce = 50f;
    [SerializeField] private Rigidbody _rb;

    private Vector3 _moveVector;
    private InputSystem_Actions _inputActions;

    private void Start() {
        _inputActions = new InputSystem_Actions();
        _inputActions.Player.Enable();
        _inputActions.Player.Move.started += OnMovement;
        _inputActions.Player.Move.canceled += OnMovement;

        if(_rb == null) _rb = GetComponent<Rigidbody>();
    }

    private void OnMovement(InputAction.CallbackContext context) {
        Vector2 temp = context.ReadValue<Vector2>();
        _moveVector = new Vector3(temp.x, 0, temp.y);
    }


    private void FixedUpdate() {
        _rb.linearDamping = _moveVector.magnitude > 0 ? MovingDrag : StaticDrag;

        _rb.AddForce(_moveVector * _movementForce, ForceMode.Force);
        _rb.AddForce(Vector3.down * Gravity, ForceMode.Force);

        if (_rb.linearVelocity.magnitude >= MovementSpeed) {
            _rb.linearVelocity = _rb.linearVelocity.normalized * MovementSpeed;
        }
    }
}
