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
// Date last modified: [11/06/23]
// Last modified by: [Veronica]
//
// -----------------------------------------------------------------------------
using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;
using UnityEngine.Windows;

public class PushPull_Block : MonoBehaviour
{
    //Item to push and pull
    [SerializeField] private GameObject _block;
    [SerializeField] private Rigidbody _blockRB;
    //Ray Lenght 
    [SerializeField] private float _raylength = 5f;
    [SerializeField] private float _pushSpeed = 2;
    private Vector3 _rayStartPoint;
    //Checks
    private bool _isActive = false;
    private bool _interacting = false;
    private bool _isMoving = false;     
    //Animation 
    private Vector3 _blockTargetPosition;
    private InputSystem_Actions _input;
    [SerializeField] private float _cd = 3f;
    private bool _onCooldown = false;
    //Player Controller
    private Rigidbody_Player_Controller _playerController;
    private Vector3 _moveVector;
    private Vector2 _facingVector;
    //Cube Face Checks 
    private float _frontDot;
    private float _rightDot;

    
    private void Start()
    {
        _input = new InputSystem_Actions();
        _input.Enable();

        _input.Player.Interact.started += OnInteract;
        _input.Player.Interact.canceled += OnInteractEnd;

        _input.Player.Move.performed += OnMovement;
        _input.Player.Move.canceled += OnMovement;
    }
    private void OnMovement(InputAction.CallbackContext context)
    {       
        Vector2 temp = context.ReadValue<Vector2>();
        _moveVector = new Vector3(temp.x, 0, temp.y);
        _facingVector = new Vector2(temp.x, temp.y);
        Debug.Log(temp);
    }
    private void OnInteract(InputAction.CallbackContext context)
    {
        RaycastHit hit;
        _interacting = true;
        if (!Physics.Raycast(transform.position, transform.forward, out hit, _raylength)) return;
        if (!hit.transform.CompareTag("Moveable")) return;
        _playerController.FreezeControls();
        _block = hit.transform.gameObject;
        _blockRB = hit.transform.GetComponent<Rigidbody>();
    }

    private void OnInteractEnd(InputAction.CallbackContext context)
    {
        _interacting = false;
        _block = null;
        _blockRB = null;
        _playerController.ResumeControls();

    }
    private void Update()
    {
        if (_interacting && _block != null && Mathf.Abs(_facingVector.y) > 0 )
        {
            _isMoving = true;
            if (!_onCooldown)
            {
                PushPull();
                
                StartCoroutine(CoolDown());
            }
        }
        else
        {
            _isMoving = false;
        }
    }
    private void FixedUpdate()
    {
        if (_blockRB == null || !_isMoving) return;
        _blockRB.transform.localPosition = Vector3.MoveTowards(_blockRB.transform.position, _blockTargetPosition, _pushSpeed * Time.fixedDeltaTime);
        _blockRB.isKinematic = true;
    }
    private void Awake()
    {
        _rayStartPoint = transform.position;
        _playerController = GetComponent<Rigidbody_Player_Controller>();
    }
    public void PushPull()
    {
        Vector3 direction = Vector3.zero;
        _blockRB.isKinematic = false;
        _frontDot = Vector3.Dot(transform.forward, _blockRB.transform.forward);
        _rightDot = Vector3.Dot(transform.forward, _blockRB.transform.right);
        //If front dot is < -0.9 or > 0.9 then it's either in front or behind
        //If the right dot is <-0.9 or >0.9 then it's either on the left or right side
        if (_frontDot <= -0.9f || _frontDot >= 0.9f)
        {
            Debug.Log(_frontDot <= -0.9f ? Vector3.back : Vector3.forward);
            direction = _frontDot <= -0.9f ? Vector3.back : Vector3.forward;
            // _blockTargetPosition = _blockRB.transform.position + (_frontDot <= -0.9f ? Vector3.back : Vector3.forward);
            //Behind or in front

        }
        else if (_rightDot <= -0.9f || _rightDot >= 0.9f)
        {
            direction = _rightDot <= -0.9f ? Vector3.left : Vector3.right;
            //_blockTargetPosition = _blockRB.transform.position + (_rightDot <= -0.9f ? Vector3.left : Vector3.right);
            //On either the left or right face
        }
        if (_facingVector.y < 0)
        {
            direction = -direction;
        }
        _blockTargetPosition = _blockRB.transform.position + direction;
        transform.parent = _blockRB.transform;
        _isActive = true;
        _blockRB.isKinematic = true;
        _isActive = false;

    }

    private IEnumerator CoolDown()
    {
        _onCooldown = true;
        yield return new WaitForSeconds(_cd);

        if (_blockRB != null)
            _blockRB.isKinematic = false;

        _onCooldown = false;
    }

    private void OnDrawGizmos()
    {
        Gizmos.DrawRay(transform.position,transform.forward * _raylength);
    }
}
