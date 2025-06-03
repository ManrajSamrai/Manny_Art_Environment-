// -----------------------------------------------------------------------------
// File: PlayerGrabAction
// Author: Szymon N
// Contributors:
// Created: 02/06/2025
// Description: Allows the player to grab poles 
// 
// Unity Version: 6000.0.37f1
// Project: [Lost Realms]
// 
// Date last modified: 03/06/2025
// Last modified by: Szymon N
//
// -----------------------------------------------------------------------------
using UnityEngine;

public class PlayerGrabAction : MonoBehaviour
{
    public KeyCode grabKey = KeyCode.E;

    private GrabbablePole _currentPole;
    private bool _isGrabbing;
    private LineRenderer _lineRenderer;

    private void Start()
    {
        _lineRenderer = GetComponent<LineRenderer>();
        _lineRenderer.positionCount = 2;
        _lineRenderer.enabled = false;
    }
    private void Update()
    {
        if (_currentPole != null && Input.GetKeyDown(grabKey))
        {
            _isGrabbing = !_isGrabbing;
            _lineRenderer.enabled = _isGrabbing;
        }
        if(_isGrabbing && _currentPole != null)
        {
            _lineRenderer.SetPosition(0, transform.position);
            _lineRenderer.SetPosition(1, _currentPole.grabPoint.position);
        }
    }
    private void OnTriggerEnter(Collider other)
    {
        Debug.Log("entereedtrigger");
        var pole = other.GetComponent<GrabbablePole>();
        Debug.Log("gotcomponent");
        if (pole != null && other == pole.triggerCollider)
        {
            _currentPole = pole;
            Debug.Log("poleset");
            _currentPole.ButtonPromptEnable();
        }

    }
    private void OnTriggerExit(Collider other)
    {
        if (_currentPole != null && other == _currentPole.triggerCollider)
        {
            _currentPole.ButtonPromptDisable();
            _currentPole = null;
            _isGrabbing = false;
            _lineRenderer.enabled = false;
        }
    }
}
