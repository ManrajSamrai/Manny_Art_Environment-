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
    private InputSystem_Actions _inputActions;
    Rigidbody_Player_Controller _player;
    bool _initialized = false;

    private void OnEnable()
    {
        if (!_initialized)
        {

            //TO DO: It would be better to have everything to do with input actions handled here and then have the player controller inherit from this

            _player = GetComponent<Rigidbody_Player_Controller>();
            _inputActions = _player.GetActionMap();
            _inputActions.Player.Interact.performed += OnInteract;
        }

        _inputActions.Enable();
        EnabledTasks();
    }
    private void OnDisable()
    {
        _inputActions.Disable();

        DisabledTasks();
    }

    protected virtual void EnabledTasks() { }
    protected virtual void DisabledTasks() { }
    protected virtual void OnInteract(InputAction.CallbackContext context) { }
}
