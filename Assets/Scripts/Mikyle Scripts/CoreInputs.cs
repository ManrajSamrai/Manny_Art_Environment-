// -----------------------------------------------------------------------------
// File: [CoreInputs]
// Author: [Mikyle Yakub]
// Contributors: [Mikyle Yakub]
// Created: [17/07/25]
// Description: [A script that can be inherited from in order to deal with all initial setup for inputs]
// 
// Unity Version: [6000.0.50f1]
// Project: [Lost Realms]
// 
// Date last modified: [17/07/25]
// Last modified by: [Mikyle Yakub]
//
// -----------------------------------------------------------------------------

using UnityEngine;
using UnityEngine.InputSystem;

public abstract class CoreInputs : MonoBehaviour
{
    protected static InputSystem_Actions _inputActions { get; private set; }
    bool _initialized = false;

    private void OnEnable()
    {
        if (!_initialized)
        {
            _inputActions = _inputActions == null ? new InputSystem_Actions() : _inputActions;

            _inputActions.Player.Move.performed += OnMovement;
            _inputActions.Player.Move.canceled += OnMovement;
            _inputActions.Player.Sprint.performed += OnSprint;
            _inputActions.Player.Interact.performed += OnInteract;
            _inputActions.Player.Attack.performed += OnAttack;
            _inputActions.Player.Drop.performed += OnDrop;
            _inputActions.Player.Activate.performed += OnUse;

            _initialized = true;
        }

        _inputActions.Player.Enable();

        EnabledTasks();
    }
    private void OnDisable()
    {
        _inputActions.Player.Disable();

        DisabledTasks();
    }

    protected virtual void EnabledTasks() { }
    protected virtual void DisabledTasks() { }

    protected virtual void OnInteract(InputAction.CallbackContext context) { }
    protected virtual void OnAttack(InputAction.CallbackContext context) { }
    protected virtual void OnDrop(InputAction.CallbackContext context) { }
    protected virtual void OnUse(InputAction.CallbackContext context) { }
    protected virtual void OnMovement(InputAction.CallbackContext context) { }
    protected virtual void OnSprint(InputAction.CallbackContext context) { }
}
