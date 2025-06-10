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
// Date last modified: [10/06/23]
// Last modified by: [Veronica]
//
// -----------------------------------------------------------------------------
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;
using UnityEngine.Windows;

public class PushPull_Block : MonoBehaviour
{
    [SerializeField] private float _raylength = 5f;
    [SerializeField] private GameObject _block;
    [SerializeField] private Rigidbody _blockRB;
    [SerializeField] private float _pushSpeed = 2;
    private bool _isActive = false;
    private bool _interacting = false;
    private Vector3 _rayStartPoint;
    private Vector3 _blockTargetPosition;
    private InputSystem_Actions _input;
    [SerializeField] private float _cd = 3f;
    private bool _onCooldown = false;

    private void Start()
    {

        //if (transform.parent == null || !transform.parent.CompareTag("Player")) return;
        _input = new InputSystem_Actions();
        _input.Enable();
        _input.Player.Interact.started += OnInteract;
        _input.Player.Interact.canceled += OnInteractEnd;

    }

    private void OnInteract(InputAction.CallbackContext context)
    {
        RaycastHit hit;
        _interacting = true;
        if (!Physics.Raycast(transform.position, transform.forward, out hit, _raylength)) return;
        if (!hit.transform.CompareTag("Moveable")) return;
        _block = hit.transform.gameObject;
        _blockRB = hit.transform.GetComponent<Rigidbody>();
    }

    private void OnInteractEnd(InputAction.CallbackContext context)
    {
        _interacting = false;
        _block = null;
        _blockRB = null;
    }


    private void Update()
    {
        if (_interacting && _block != null && !_onCooldown)
        {
            Push();
            StartCoroutine(CoolDown());
        }
    }
    private void Awake()
    {
        _rayStartPoint = transform.position;
    }
    public void Push()
    {

        _blockRB.isKinematic = false;
        float frontDot = Vector3.Dot(transform.forward, _blockRB.transform.forward);
        float rightDot = Vector3.Dot(transform.forward, _blockRB.transform.right);
        //If front dot is < -0.9 or > 0.9 then it's either in front or behind
        //If the right dot is <-0.9 or >0.9 then it's either on the left or right side
        if (frontDot <= -0.9f || frontDot >= 0.9f)
        {
            Debug.Log(frontDot <= -0.9f ? Vector3.back : Vector3.forward);
            _blockTargetPosition = _blockRB.transform.position + (frontDot <= -0.9f ? Vector3.back : Vector3.forward);
            //Behind or infronnt000
        }else if(rightDot <= -0.9f || rightDot >= 0.9f)
        {
            _blockTargetPosition = _blockRB.transform.position + (rightDot <= -0.9f ? Vector3.left : Vector3.right);
            //On either the left or right face
        }
        transform.parent = _blockRB.transform;
        _isActive = true;
        _blockRB.isKinematic = true;
        _isActive = false;


    }
    public void Pull()
    {

    }

    private void FixedUpdate()
    {
        if (_blockRB == null) return;
        _blockRB.transform.position = Vector3.MoveTowards(_blockRB.transform.position, _blockTargetPosition, _pushSpeed * Time.fixedDeltaTime);
        _blockRB.isKinematic = true;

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
