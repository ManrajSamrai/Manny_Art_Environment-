// -----------------------------------------------------------------------------
// File: [Push_Block]
// Author: [Veronica]
// Contributors: [Veronica, Jake Finney, Alex Costin]
// Created: [10/06/25]
// Description: [Push and pull block ]
// 
// Unity Version: [6000.0.50f1]
// Project: [Lost Realms]
// 
// Date last modified: [13/07/25]
// Last modified by: [Veronica]
//
// -----------------------------------------------------------------------------
using LostRealms.Level;
using LostRealms.Player;
using System.Collections;
using System.Runtime.CompilerServices;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;
using UnityEngine.Splines;
using UnityEngine.UIElements;
using UnityEngine.Windows;
using FMODUnity;
using static UnityEngine.UI.Image;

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


    [Header("Speed & Push CD")]
    [SerializeField, Range(0, 5f)] private float _pushSpeed = 2;
    [SerializeField, Range(1, 5F)] private float _pushCd = 3f;

    [Header("Interaction Distance")]
    [SerializeField] private float _maxDistance = 2.5f;
    [Header("Grid Puzzle")]
    [SerializeField, Tooltip("Position the cube needs to match in order to trigger part of a puzzle.")] private Transform _puzzleLocationPoint;
    [SerializeField, Tooltip("The objects to trigger when the block is in the required position")] private Switchable_Base[] _puzzleTargets;
    //Checks
    private bool _interacting = false;
    private bool _isMoving = false;
    private bool _onCooldown = false;
    private bool _isFalling = false;
    private bool validDirection = false;

    //Animation 
    private Vector3 _blockTargetPosition;

    //Player Controller
    private InputSystem_Actions _input;
    private Rigidbody_Player_Controller _playerController;
    private Vector3 _moveVector;
    private Vector2 _facingVector;
    private bool _grounded;

    //Rays/falling check
    private RaycastHit _hit;
    private Vector3 _rayStartPoint;
    private Vector3 _boxHalfExtents = new Vector3(1f, 1f, 1f);
    private float _offset = .5f;
    private Vector3 _localPlayerDirection;
    private Vector3 _origin;
    private Vector3 _startPos;
    private Vector3 _localPlayerDir;
    private Vector3 _wallRay;
    private Vector3 _savedDirection;
    private bool _isForBack = false;
    private FixedJoint _fixedJoint;
    private Coroutine _pushCoroutine;

    StudioEventEmitter _movingBlock;
    private void Awake()
    {
        _movingBlock = GetComponent<StudioEventEmitter>();

        _block = transform.gameObject;
        _blockRB = GetComponent<Rigidbody>();
        _isMoving = false;
        _facingVector = Vector2.zero;
        _startPos = transform.position;
        _rayStartPoint = transform.position;
        _playerController = GetComponent<Rigidbody_Player_Controller>();

        StartCoroutine(FallingCheck());
        StartCoroutine(Respawner());
        StartCoroutine(PerformPuzzleCheck());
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

        _localPlayerDir = transform.InverseTransformPoint(_playerController.transform.localPosition);

        validDirection = false;

        switch (onSelect)
        {
            case DirectionSelector.ForwardBackDirection:
                validDirection = Mathf.Abs(_localPlayerDir.z) > Mathf.Abs(_localPlayerDir.x);
                break;
            case DirectionSelector.SidewaysDirection:
                validDirection = Mathf.Abs(_localPlayerDir.x) > Mathf.Abs(_localPlayerDir.z);
                break;
            case DirectionSelector.AllDirection:
                validDirection = true;
                break;
        }

        if (!validDirection) { return; }
        _interacting = !_interacting;
        if (_interacting)
        {
            _playerController.FreezeControls();
            StartCoroutine(CheckPlayerDistance());
            _fixedJoint = transform.AddComponent<FixedJoint>();
            _fixedJoint.connectedBody = _playerController.GetComponent<Rigidbody>();
        }
        else
        {
            _playerController.ResumeControls();
            //_fixedJoint.connectedBody = null;
            Destroy(_fixedJoint);
        }

    }

    private void OnMovement(InputAction.CallbackContext context)
    {
        Vector2 temp = context.ReadValue<Vector2>();
        //if (temp == Vector2.zero || !_interacting || _block == null || _onCooldown || _isFalling) //|| _isMoving
            //return;
        if (temp == Vector2.zero) {
            _isMoving = false;
            if (_pushCoroutine != null) StopCoroutine(_pushCoroutine);
            return;
        }
        _moveVector = new Vector3(temp.x, 0, temp.y);
        _facingVector = new Vector2(temp.x, temp.y);
        
        if (Mathf.Abs(temp.y) <= 0)
        {
            _isMoving = false;
            return;
        }

        //PushPull();
        _isMoving = true;
        //StartCoroutine(CoolDown());
        if (_pushCoroutine != null)
        {
            StopCoroutine(_pushCoroutine);
        }
        _pushCoroutine = StartCoroutine(HandleConstant());
        
    }

    private IEnumerator HandleConstant() //ToDo: Fix slight latency from switching keys
    {
        while (_isMoving)
        {
            PushPull();
            _onCooldown = true;
            yield return new WaitForSeconds(_pushCd);
            _onCooldown = false;
        }
    }

    private void FixedUpdate()
    {
        //if (transform.parent != currentParent) Debug.Break();
        if (_blockRB == null || !_isMoving || _isFalling) return; 
        _blockRB.transform.localPosition = Vector3.MoveTowards(_blockRB.transform.localPosition, _blockTargetPosition , _pushSpeed * Time.fixedDeltaTime);
        _blockRB.isKinematic = true;

    }
    public void PushPull()
    {
        if (_onCooldown) return;
        if (_blockRB == null || _playerController == null) return;
        _blockRB.isKinematic = false;
        Vector3 direction = Vector3.zero;
        //TODO: FIX .PLAY() BRICKS GAME
        //_movingBlock.Play();
        _localPlayerDirection = _blockRB.transform.InverseTransformPoint(_playerController.transform.position);

        float _rayLength = 1f;


        switch (onSelect)
        {
            case DirectionSelector.ForwardBackDirection:
                if (Mathf.Abs(_localPlayerDirection.z) > Mathf.Abs(_localPlayerDirection.x))
                {
                    _isForBack = true;
                    direction = (_localPlayerDirection.z > 0) ? Vector3.back : Vector3.forward;
                }
                break;

            case DirectionSelector.SidewaysDirection:
                if (Mathf.Abs(_localPlayerDirection.x) > Mathf.Abs(_localPlayerDirection.z))
                {
                    _isForBack = false;
                    direction = (_localPlayerDirection.x > 0) ? Vector3.left : Vector3.right;
                }
                break;

            case DirectionSelector.AllDirection:
                if (Mathf.Abs(_localPlayerDirection.z) > Mathf.Abs(_localPlayerDirection.x))
                {
                    _isForBack = true;
                    direction = (_localPlayerDirection.z > 0) ? Vector3.back : Vector3.forward;
                }
                else
                {
                    direction = (_localPlayerDirection.x > 0) ? Vector3.left : Vector3.right;
                    _isForBack = false;
                }
                break;
        }
        if (_facingVector.y < 0)
        {
            direction = -direction;
            _rayLength = 1.5f;
        }
        RaycastHit[] hitInfo = Physics.RaycastAll(_blockRB.transform.position, direction, _rayLength);

        for (int i = 0; i < hitInfo.Length; i++)
        {
            Transform tran = hitInfo[i].transform;
            Rigidbody hitRB = hitInfo[i].rigidbody;
            bool isAttachedToPlayer = _fixedJoint != null && hitRB != null && _fixedJoint.connectedBody == hitRB;
            if (!tran.CompareTag("Player") && !isAttachedToPlayer && !hitInfo[i].collider.isTrigger)
            {
                Debug.Log("Blocked by: " + tran.name);
                _blockTargetPosition = _blockRB.transform.localPosition;
                _isMoving = false;
                _blockRB.isKinematic = false;
                return;
            }
        }
        _blockTargetPosition = _blockRB.transform.localPosition + direction;
        _isMoving = true;
        _blockRB.isKinematic = true;

        _savedDirection = direction;

    }
    private IEnumerator FallingCheck()
    {
        if (_blockRB == null || _isMoving) yield break;

        while (_blockRB != null)
        {
            //yield return new WaitForSeconds(.5f);
            _origin = transform.position + Vector3.down * _offset;
            _grounded = GroundSlopeCheck();


            if (!_grounded && !_isFalling)
            {
                _isFalling = true;
                _blockRB.isKinematic = false;
                if (_playerController != null)
                {
                    if (_fixedJoint != null) Destroy(_fixedJoint);
                    _playerController.ResumeControls();
                }
            }
            yield return null;
        }
    }
    private IEnumerator CoolDown()
    {
        _onCooldown = true;
        yield return new WaitForSeconds(_pushCd);
        //_isMoving = false;
        //_moveVector = Vector3.zero;
        //_facingVector = Vector2.zero;
        _onCooldown = false;
    }

    private bool GroundSlopeCheck()
    {

        for (int x = 0; x < 4; x++)
        {
            Vector3 rayOffset = Vector3.zero;
            if (x == 0 || x == 1)
            {
                rayOffset = x == 1 ? new Vector3(-transform.localScale.x, 0, transform.localScale.z) : new Vector3(-transform.localScale.x, 0, -transform.localScale.z);

            }
            else
            {
                rayOffset = x == 2 ? new Vector3(transform.localScale.x, 0, -transform.localScale.z) : new Vector3(transform.localScale.x, 0, transform.localScale.z);
            }
            Vector3 rayStart = transform.position + rayOffset * 0.45f;
            RaycastHit[] hits = Physics.RaycastAll(rayStart, Vector3.down, 1f);

            foreach (RaycastHit hit in hits)
            {
                if (hit.collider.isTrigger) continue;

                float angle = Vector3.Angle(hit.normal, Vector3.up);
                if (angle != 0)
                {
                    Vector3 pivotOffset = new Vector3(0, 0.5f, 0);

                    //transform.position += transform.rotation * pivotOffset;
                    //transform.rotation = _isForBack ? Quaternion.Euler(angle, 0, 0) : Quaternion.Euler(0, 0, angle);
                    //_interacting = false;
                    //if (_fixedJoint != null) Destroy(_fixedJoint);//_fixedJoint.connectedBody = null;
                    //_playerController.ResumeControls();
                    //transform.position -= transform.rotation * pivotOffset;
                    //PushPull();
                    //_blockTargetPosition = _blockRB.transform.localPosition;
                    //_isMoving = false;
                    //_blockRB.isKinematic = false;
                    //_moveVector = Vector3.zero;
                    //_facingVector = Vector2.zero;

                }


                return true;
            }
        }
        return false;
    }
    private IEnumerator Respawner()
    {
        WaitForSeconds halfSecond = new WaitForSeconds(0.5f);

        while (gameObject.activeSelf)
        {
            yield return halfSecond;

            if (!_isFalling)
                continue;

            float elapsedTime = 0f;

            while (elapsedTime < 5f)
            {
                yield return halfSecond;
                elapsedTime += 0.5f;

                _origin = transform.position + Vector3.down * 1f;
                bool hasLanded = GroundSlopeCheck();

                if (hasLanded)
                {
                    ResetBlock();
                    break;
                }
            }

            if (_isFalling)
            {
                _blockRB.transform.position = _startPos;
                ResetBlock();
            }
        }
    }

    private void ResetBlock()
    {
        _blockRB.isKinematic = true;
        _moveVector = Vector3.zero;
        _facingVector = Vector2.zero;
        _isFalling = false;
        _grounded = true;

        if (_playerController != null)
        {
            //_fixedJoint.connectedBody = null;
            if (_fixedJoint != null) Destroy(_fixedJoint);
            _playerController.ResumeControls();
        }
    }
    private IEnumerator CheckPlayerDistance()
    {
        while (_interacting)
        {
            float distance = Vector3.Distance(_playerController.transform.position, transform.position);
            if (distance > _maxDistance)
            {
                Debug.Log("Player too far, cancelling interaction.");
                _interacting = false;
                _playerController.ResumeControls();
                if (_fixedJoint != null) Destroy(_fixedJoint);
                break;
            }
            yield return new WaitForSeconds(0.2f);
        }
    }

    private IEnumerator PerformPuzzleCheck()
    {
        while (gameObject.activeSelf)
        {
            if (!_interacting) yield return null;
            PuzzelCheck();
            yield return new WaitForSeconds(0.25f);
        }
    }

    private void PuzzelCheck()
    {
        if (_puzzleLocationPoint == null) { return; }

        for (int i = 0; i < _puzzleTargets.Length; i++) {
            Switchable_Base targ = _puzzleTargets[i];
            targ.Switch(this, _blockRB.position == _puzzleLocationPoint.position);
        }
    }
    private void OnDrawGizmos()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawRay(transform.position + new Vector3(-transform.localScale.x, 0, transform.localScale.z) * 0.40f, Vector3.down * 1f);
        Gizmos.DrawRay(transform.position + new Vector3(transform.localScale.x, 0, transform.localScale.z) * 0.40f, Vector3.down * 1f);
        Gizmos.DrawRay(transform.position + new Vector3(-transform.localScale.x, 0, -transform.localScale.z) * 0.40f, Vector3.down * 1f);
        Gizmos.DrawRay(transform.position + new Vector3(transform.localScale.x, 0, -transform.localScale.z) * 0.40f, Vector3.down * 1f);


    }
}