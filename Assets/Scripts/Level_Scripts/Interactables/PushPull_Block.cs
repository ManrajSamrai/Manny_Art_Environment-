// -----------------------------------------------------------------------------
// File: [Push_Block]
// Author: [Veronica]
// Contributors: [Veronica, Jake Finney]
// Created: [10/06/25]
// Description: [Push and pull block ]
// 
// Unity Version: [6000.0.37f1]
// Project: [Lost Realms]
// 
// Date last modified: [16/06/23]
// Last modified by: [Veronica]
//
// -----------------------------------------------------------------------------
using LostRealms.Level;
using LostRealms.Player;
using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;
using UnityEngine.Windows;

public class PushPull_Block : MonoBehaviour, LostRealms.Level.IInteractable
{
    public enum DirectionSelector
    {
        ForwardBackDirection,
        SidewaysDirection,
        AllDirection
    }
    public DirectionSelector onSelect;

    //Item to push and pull
    [Header("Grabbed Object"), Tooltip("Shows what object you're interacting with, and make sure the object youre interacting with has the tag Moveable")]
    [SerializeField] private GameObject _block;
    [SerializeField] private Rigidbody _blockRB;
    [Header("Speed & CD")]
    [SerializeField, Range(0,5f)] private float _pushSpeed = 2;
    [SerializeField] private float _cd = 3f;

    //Checks
    private bool _isActive = false;
    private bool _interacting = false;
    private bool _isMoving = false;
    private bool _doneMoving = false;
    private bool _onCooldown = false;


    //Animation 
    private Vector3 _blockTargetPosition;
    private InputSystem_Actions _input;
    //Player Controller
    private Rigidbody_Player_Controller _playerController;
    private Vector3 _moveVector;
    private Vector2 _facingVector;
    //Rays
    RaycastHit hit;
    private Vector3 _rayStartPoint;
    private float _raylength = 1f;
    //Cube Face Checks 
    private float _frontDot;
    private float _rightDot;
    private Vector3 _localPlayerDirection;

    private void Awake()
    {
        _rayStartPoint = transform.position;
        _playerController = GetComponent<Rigidbody_Player_Controller>();

    }

    public void Interact(Player_item_Handler player)
    {
        if (_input == null)
        {
            _input = player.Player.GetActionMap();
            _input.Player.Move.performed += OnMovement;
            _input.Player.Move.canceled += OnMovement;
        }

        if (_playerController == null)
        {
            _playerController = player.Player;
        }

        Vector3 localPlayerDir = transform.InverseTransformPoint(_playerController.transform.position);

        bool validDirection = false;

        switch (onSelect)
        {
            case DirectionSelector.ForwardBackDirection:
                validDirection = Mathf.Abs(localPlayerDir.z) > Mathf.Abs(localPlayerDir.x);
                break;
            case DirectionSelector.SidewaysDirection:
                validDirection = Mathf.Abs(localPlayerDir.x) > Mathf.Abs(localPlayerDir.z);
                break;
            case DirectionSelector.AllDirection:
                validDirection = true; 
                break;
        }

        if (!validDirection){return;}
        _interacting = !_interacting;
        if (_interacting)
        {
            _playerController.FreezeControls();
        }
        else
        {
            _playerController.ResumeControls();
        }
        _block = transform.gameObject;
        _blockRB = GetComponent<Rigidbody>();
        _isMoving = false;
        _facingVector = Vector2.zero;
        player.transform.SetParent(_blockRB.transform);

    }

    private void OnMovement(InputAction.CallbackContext context)
    {
        //Vector2 temp = context.ReadValue<Vector2>();
        //_moveVector = new Vector3(temp.x, 0, temp.y);
        //_facingVector = new Vector2(temp.x, temp.y);
        //Debug.Log(temp);

        //Vector2 temp = context.ReadValue<Vector2>();
        //if (_block == null || !_interacting || _isMoving) return;
        //if (temp == Vector2.zero) return;
        //_moveVector = new Vector3(temp.x, 0, temp.y);
        //_facingVector = new Vector2(temp.x, temp.y);
        //_isMoving = true;


        Vector2 temp = context.ReadValue<Vector2>(); 
        if (temp == Vector2.zero || _isMoving || !_interacting || _block == null || _onCooldown)
            return;
        _moveVector = new Vector3(temp.x, 0, temp.y);
        _facingVector = new Vector2(temp.x, temp.y);
        switch (onSelect)
        {
            case DirectionSelector.ForwardBackDirection:
                //A&D is disabled 
                
                break;
            case DirectionSelector.SidewaysDirection:
                //W&S is disabled
                break;
        }
        PushPull();
        _isMoving = true;
        StartCoroutine(CoolDown());

    }

    //private void OnInteract(InputAction.CallbackContext context)
    //{
    //    RaycastHit hit;
    //    _interacting = true;
    //    if (!Physics.Raycast(transform.position, transform.forward, out hit, _raylength)) return;
    //    if (!hit.transform.CompareTag("Moveable")) return;
    //    _playerController.FreezeControls();
    //    _block = hit.transform.gameObject;
    //    _blockRB = hit.transform.GetComponent<Rigidbody>();
    //    _isMoving = false;
    //    _facingVector = Vector2.zero;
    //}

    //private void OnInteractEnd(InputAction.CallbackContext context)
    //{
    //    //if (!_isMoving) { return; }
    //    _interacting = false;
    //    _block = null;
    //    _blockRB = null;
    //    _playerController.ResumeControls();

    //}
    private void Update()
    {
        //if (_interacting && _block != null && Mathf.Abs(_facingVector.y) > 0)
        //{
        //    _isMoving = true;
        //    if (!_onCooldown)
        //    {
        //        PushPull();

        //        StartCoroutine(CoolDown());
        //    }
        //}
        //else
        //{
        //    _isMoving = false;
        //}
    }
    private void FixedUpdate()
    {
        if (_blockRB == null || !_isMoving) return; // || !_isMoving
        _blockRB.transform.localPosition = Vector3.MoveTowards(_blockRB.transform.position, _blockTargetPosition, _pushSpeed * Time.fixedDeltaTime);
        _blockRB.isKinematic = true;
    }
    //public void PushPull()
    //{
    //    _blockRB.isKinematic = false;
    //    _frontDot = Vector3.Dot(transform.forward, _blockRB.transform.forward);
    //    _rightDot = Vector3.Dot(transform.forward, _blockRB.transform.right);
    //    Vector3 direction = Vector3.zero;

    //    switch (onSelect)
    //    {
    //        case DirectionSelector.ForwardBackDirection:

    //            if (_frontDot <= -0.9f || _frontDot >= 0.9f)
    //            {
    //                Debug.Log(_frontDot <= -0.9f ? Vector3.back : Vector3.forward);
    //                direction = _frontDot <= -0.9f ? Vector3.back : Vector3.forward;
    //                // _blockTargetPosition = _blockRB.transform.position + (_frontDot <= -0.9f ? Vector3.back : Vector3.forward);
    //                //Behind or in front
    //                if (_facingVector.y < 0)
    //                {
    //                    direction = -direction;
    //                }

    //            }
    //            break;
    //        case DirectionSelector.SidewaysDirection:

    //            if (_rightDot <= -0.9f || _rightDot >= 0.9f)
    //            {
    //                direction = _rightDot <= -0.9f ? Vector3.left : Vector3.right;
    //                //_blockTargetPosition = _blockRB.transform.position + (_rightDot <= -0.9f ? Vector3.left : Vector3.right);
    //                //On either the left or right face
    //                if (_facingVector.y < 0)
    //                {
    //                    direction = -direction;
    //                }
    //            }
    //            break;
    //        case DirectionSelector.AllDirection:


    //            break;
    //    };
    //    //If front dot is < -0.9 or > 0.9 then it's either in front or behind
    //    //If the right dot is <-0.9 or >0.9 then it's either on the left or right side
    //    _blockTargetPosition = _blockRB.transform.position + direction;       
    //    _isActive = true;
    //    _blockRB.isKinematic = true;
    //    _isActive = false;

    //}
    public void PushPull()
    {
        if (_blockRB == null || _playerController == null)  return;
        _blockRB.isKinematic = false;
        Vector3 direction = Vector3.zero;
         _localPlayerDirection = _blockRB.transform.InverseTransformPoint(_playerController.transform.position);

        switch (onSelect)
        {
            case DirectionSelector.ForwardBackDirection:
                if (Mathf.Abs(_localPlayerDirection.z) > Mathf.Abs(_localPlayerDirection.x))
                {
                    direction = (_localPlayerDirection.z > 0) ? Vector3.back : Vector3.forward;
                }
                break;

            case DirectionSelector.SidewaysDirection:
                if (Mathf.Abs(_localPlayerDirection.x) > Mathf.Abs(_localPlayerDirection.z))
                {
                    direction = (_localPlayerDirection.x > 0) ? Vector3.left : Vector3.right;
                }
                break;

            case DirectionSelector.AllDirection:
                if (Mathf.Abs(_localPlayerDirection.z) > Mathf.Abs(_localPlayerDirection.x))
                {
                    direction = (_localPlayerDirection.z > 0) ? Vector3.back : Vector3.forward;
                }
                else
                {
                    direction = (_localPlayerDirection.x > 0) ? Vector3.left : Vector3.right;
                }
                break;
        }
        if (_facingVector.y < 0)
        {
            direction = -direction;
        }
        _blockTargetPosition = _blockRB.transform.position + direction;
        _isMoving = true;
        _blockRB.isKinematic = true;
    }


    private IEnumerator CoolDown()
    {
        _onCooldown = true;
        yield return new WaitForSeconds(_cd);
        _isMoving = false; 
        _moveVector = Vector3.zero;
        _facingVector = Vector2.zero;
        _onCooldown = false;

    }
}