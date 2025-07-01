// -----------------------------------------------------------------------------
// File: [Rigidbody_Player_Controller]
// Author: [Jake Finney]
// Contributors: [Jake Finney,Alex Costin]
// Created: [09/06/2025]
// Description: [Basic rigidbody player controller]
// 
// Unity Version: [6000.0.50f1]
// Project: [Lost Realms]
// 
// Date last modified: [01/07/2025]
// Last modified by: [Alex Costin]
//
// -----------------------------------------------------------------------------
using LostRealms.Player;
using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody))]
public class Rigidbody_Player_Controller : MonoBehaviour //Make it set movement speed to always be x value when holding an item of a higher weight type than Light
{
    public float MovementSpeed { get => _movementSpeed; set => UpdateMovementSpeed(value); }
    public float StaticDrag = 10f;
    public float MovingDrag = 0.1f;
    public float Gravity = 9.62f;
    public bool ControlsFrozen { get => !_inputEnabled; private set { } }
    public bool Respawning { get => _respawning; private set { } }
    public float BaseSpeed { get; private set; }

    [SerializeField] private Player_item_Handler _itemHandler;
    [SerializeField] private float _movementSpeed = 10f;
    [SerializeField] private float _movementForce = 50f;
    [SerializeField] private float _rotationSpeed = 10f;
    [SerializeField] private Rigidbody _rb;

    private Vector3 _moveVector;
    private InputSystem_Actions _inputActions;
    private Camera _mainCam;
    private float _cameraRotation = 0;
    private bool _inputEnabled = true;
    private bool _respawning = false;
    private Vector3 _externalForce = Vector3.zero;
    // temporary - Itsa me Mattia
    private Animator _animator;
    


    private void Awake() {
        _inputActions = new InputSystem_Actions();
        _inputActions.Player.Enable();
        _inputActions.Player.Move.performed += OnMovement;
        _inputActions.Player.Move.canceled += OnMovement;
        BaseSpeed = MovementSpeed;
        _animator = GetComponent<Animator>();
    }

    private void Start() {
        if (_rb == null) _rb = GetComponent<Rigidbody>();
        if (_mainCam == null) _mainCam = Camera.main;
    }

    private void OnMovement(InputAction.CallbackContext context) {
        Vector2 temp = context.ReadValue<Vector2>();
        _moveVector = new Vector3(temp.x, 0, temp.y);

    }

    public void FreezeControls() => _inputEnabled = false;

    public void ResumeControls() => _inputEnabled = true;

    public void Respawn(Vector3 respawnPosition, float delay = 0) => StartCoroutine(DoRespawn(respawnPosition, delay));

    public InputSystem_Actions GetActionMap() => _inputActions;

    public void AddExternalForce(Vector3 force, bool reset = false) {
        if(force == Vector3.zero || reset) {
            _externalForce = Vector3.zero;
            return;
        }
        _externalForce += force;
    }

    private IEnumerator DoRespawn(Vector3 respawnPosition, float delay = 0) {
        _respawning = true;
        _rb.isKinematic = true;
        yield return new WaitForSeconds(delay);
        _rb.position = respawnPosition;
        _rb.isKinematic = false;
        _rb.linearVelocity = Vector3.zero;
        _rb.angularVelocity = Vector3.zero;
        _respawning = false;
    }

    private void UpdateMovementSpeed(float speed) {
        if(_itemHandler.State == Player_item_Handler.InventoryState.HasItem && _itemHandler.HeldItem.ItemWeight != LostRealms.Items.WeightGroup.Light) {
            //Check item weight
            float targSpeed = BaseSpeed * _itemHandler.HeldItem.SpeedMultiplier;
            _movementSpeed = Mathf.Clamp(speed, 0, targSpeed);
            return;
        }
        _movementSpeed = speed;

    }

    public void ResetMovementSpeed() {
        _movementSpeed = BaseSpeed;
    }

    private void FixedUpdate() {
        if (Respawning) return;
        _cameraRotation = _mainCam.transform.rotation.eulerAngles.y;
        Vector3 camVector = _mainCam.transform.right * _moveVector.x + _mainCam.transform.forward * _moveVector.z;
        if (_moveVector == Vector3.zero) camVector = Vector3.zero;

        if(Physics.Raycast(_rb.position, Vector3.down, out RaycastHit hit, 1.25f)) {
            _rb.linearDamping = _moveVector.magnitude > 0 ? MovingDrag : StaticDrag;
        } else {
            _rb.linearDamping = 0.05f; //Falling
        }
        _rb.AddForce(Vector3.down * Gravity, ForceMode.Acceleration);

        if (!_inputEnabled) return;

        if (_moveVector != Vector3.zero) {
            _rb.rotation = Quaternion.Slerp(_rb.rotation, Quaternion.LookRotation(new Vector3(camVector.x, 0, camVector.z), Vector3.up), _rotationSpeed * Time.fixedDeltaTime);
        }

        _rb.AddForce(new Vector3(camVector.x, 0, camVector.z) * _movementForce + _externalForce, ForceMode.Force); //Creating a new vector to ensure y is always 0, due to a bug where angling the camera downwards could allow the player to "fly"
        float totalSpeed = Mathf.Abs(_rb.linearVelocity.x) + Mathf.Abs(_rb.linearVelocity.z);
        if (totalSpeed >= MovementSpeed) {
            _rb.linearVelocity = Vector3.ClampMagnitude(new Vector3(camVector.x * MovementSpeed, 0, camVector.z * MovementSpeed), MovementSpeed) + new Vector3(0, _rb.linearVelocity.y, 0);
        }

        // TO DO: add an animation for Koa walking.
        _animator.SetFloat("speed", _rb.linearVelocity.magnitude);

    }





}
