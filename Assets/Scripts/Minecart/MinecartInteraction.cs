// -----------------------------------------------------------------------------
// File: MinecartInteraction
// Author: Szymon N
// Contributors:
// Created: 17/06/2025
// Description: Allows the player to ride minecarts
// 
// Unity Version: 6000.0.50f1
// Project: [Lost Realms]
// 
// Date last modified: 23/07/2025
// Last modified by: Szymon N
//
// -----------------------------------------------------------------------------
using System.Collections;
using UnityEngine;

public class MinecartInteraction : MonoBehaviour
{
    public KeyCode interactKey = KeyCode.E;
    public KeyCode attackLeftKey = KeyCode.Mouse0;
    public KeyCode attackRightKey = KeyCode.Mouse1;
    public bool IsInCart()
    {
        return _playerInCart;
    }

    private Minecart _minecart;
    private Rigidbody_Player_Controller _playerController;
    private Rigidbody _playerRb;
    private bool _playerInsideTrigger = false;
    private bool _playerInCart = false;

    private float attackDuration = 1f;
    private float attackCooldown = 1f;

    private float attackActiveTimer = 0f;
    private float attackCooldownTimer = 0f;

    private enum AttackDirection { None, Left, Right }
    private AttackDirection currentAttack = AttackDirection.None;

    private void Start()
    {
        _playerController = GetComponent<Rigidbody_Player_Controller>();
        _playerRb = GetComponent<Rigidbody>();
    }

    private void OnTriggerStay(Collider other)
    {
        if (_playerInCart) return;

        var minecart = other.GetComponentInParent<Minecart>();

        if (minecart != null && other == minecart.triggerCollider)
        {
            _minecart = minecart;
            _playerInsideTrigger = true;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        var minecart = other.GetComponentInParent<Minecart>();

        if (minecart != null && other == minecart.triggerCollider)
        {
            _playerInsideTrigger = false;

            if (!_playerInCart)
            {
                _minecart = null;
            }
        }
    }

    private void Update()
    {
        if (_playerInsideTrigger && !_playerInCart && Input.GetKeyDown(interactKey))
        {
            EnterCart();
        }

        if (_playerInCart)
        {
            HandleAttack();

            if (_minecart != null && !_minecart.isMoving)
            {
                ExitCart();
            }
        }
    }
    //============================  MINECART METHOD ========================================================================
    private void EnterCart()
    {
        if (_minecart == null || _minecart.enterSeat == null) return;

        _playerInCart = true;

        if (_playerController != null)
            _playerController.enabled = false;

        if (_playerRb != null)
        {
            _playerRb.isKinematic = true;
            _playerRb.detectCollisions = false;
            _playerRb.linearVelocity = Vector3.zero;
            _playerRb.angularVelocity = Vector3.zero;
        }

        transform.SetParent(_minecart.transform);
        transform.position = _minecart.enterSeat.position;
        transform.rotation = _minecart.enterSeat.rotation;

        _minecart.StartMoving();
    }

    private void ExitCart()
    {
        if (_minecart == null || _minecart.exitPoint == null) return;

        _playerInCart = false;

        if (_playerController != null)
            _playerController.enabled = false;

        transform.SetParent(null);

        Vector3 targetPosition = _minecart.exitPoint.position + Vector3.up * 0.2f;
        transform.position = targetPosition;

        if (_playerRb != null)
        {
            _playerRb.isKinematic = false;
            _playerRb.detectCollisions = true;
            _playerRb.linearVelocity = Vector3.zero;
            _playerRb.angularVelocity = Vector3.zero;
        }

        if (_playerController != null)
            _playerController.enabled = true;

        _minecart = null;
    }
    //============================  ATTACK METHODS ========================================================================
    private void HandleAttack()
    {
        if (attackActiveTimer <= 0 && attackCooldownTimer <= 0)
        {
            if (Input.GetKeyDown(attackLeftKey))
            {
                currentAttack = AttackDirection.Left;
                attackActiveTimer = attackDuration;
            }
            else if (Input.GetKeyDown(attackRightKey))
            {
                currentAttack = AttackDirection.Right;
                attackActiveTimer = attackDuration;
            }
        }

        if (attackActiveTimer > 0)
        {
            attackActiveTimer -= Time.deltaTime;

            PerformAttackHit();

            if (attackActiveTimer <= 0)
            {
                attackCooldownTimer = attackCooldown;
                currentAttack = AttackDirection.None;
            }
        }
        else if (attackCooldownTimer > 0)
        {
            attackCooldownTimer -= Time.deltaTime;
        }
    }
    private void PerformAttackHit()
    {
        Vector3 hitPoint = transform.position;

        if (currentAttack == AttackDirection.Left)
            hitPoint -= transform.right * 1f;
        else if (currentAttack == AttackDirection.Right)
            hitPoint += transform.right * 1f;

        float radius = 0.5f;
        Collider[] hits = Physics.OverlapSphere(hitPoint, radius);

        foreach (var hit in hits)
        {
            var lever = hit.GetComponent<MinecartLever>();
            if (lever != null)
            {
                lever.TryActivate(this);
            }
        }
    }

    private void OnDrawGizmos()
    {
        if (!_playerInCart || currentAttack == AttackDirection.None) return;

        Gizmos.color = Color.red;

        if (currentAttack == AttackDirection.Left)
        {
            Vector3 left = transform.position - transform.right * 1f;
            Gizmos.DrawWireSphere(left, 0.5f);
        }
        else if (currentAttack == AttackDirection.Right)
        {
            Vector3 right = transform.position + transform.right * 1f;
            Gizmos.DrawWireSphere(right, 0.5f);
        }
    }

}