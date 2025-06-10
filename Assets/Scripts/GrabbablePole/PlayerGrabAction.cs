// -----------------------------------------------------------------------------
// File: PlayerGrabAction
// Author: Szymon N
// Contributors:
// Created: 02/06/2025
// Description: Allows the player to grab poles and swing on poles, set poles swing the player a set distance
// while regular poles allow the player to swing on them manually
// 
// Unity Version: 6000.0.50f1
// Project: [Lost Realms]
// 
// Date last modified: 09/06/2025
// Last modified by: Szymon N
//
// -----------------------------------------------------------------------------
using System.Collections;
using UnityEngine;

public class PlayerGrabAction : MonoBehaviour
{
    public KeyCode grabKey = KeyCode.E;
    public float swingForce = 10f;
    public float spring = 100f;
    public float damper = 5f;
    public float liftForce = 10f;

    private GrabbablePole _currentPole;
    private bool _isGrabbing;
    private LineRenderer _lineRenderer;
    private Rigidbody _rb;
    private SpringJoint _joint;
    private bool _isReversing = false;

    private void Start()
    {
        _rb = GetComponent<Rigidbody>();
        _lineRenderer = GetComponent<LineRenderer>();
        _lineRenderer.positionCount = 2;
        _lineRenderer.enabled = false;
    }

    private void Update()
    {
        if (_currentPole != null && Input.GetKeyDown(grabKey))
        {
            if (_isGrabbing && _currentPole.isSetPole)
                return;

            if (_isGrabbing)
            {
                ReleasePole();
            }
            else
            {
                GrabPole();
            }
        }

        if (_isGrabbing && _currentPole != null)
        {
            _lineRenderer.SetPosition(0, transform.position);
            _lineRenderer.SetPosition(1, _currentPole.grabPoint.position);
            HandleSwingInput();
        }
    }

    // --- SET POLE METHODS -------------------------------------------------------------------------------------------

    private IEnumerator PerformSetPoleSwing()
    {
        //set poles will swing the player from the starting position to the end position, while disabling input

        float duration = 1f; // speed of the swing
        float timeElapsed = 0f;

        Vector3 start = transform.position;
        Vector3 end = _isReversing ? _currentPole.returnEndLocation.position : _currentPole.setPoleEndLocation.position;
        Vector3 center = (_currentPole.grabPoint.position + start + end) / 3f + Vector3.up * 3f;

        while (timeElapsed < duration)
        {
            float t = timeElapsed / duration;

            Vector3 startToCenter = Vector3.Lerp(start, center, t);
            Vector3 centerToEnd = Vector3.Lerp(center, end, t);
            Vector3 arcPosition = Vector3.Lerp(startToCenter, centerToEnd, t);

            transform.position = arcPosition;

            _lineRenderer.SetPosition(0, transform.position);
            _lineRenderer.SetPosition(1, _currentPole.grabPoint.position);

            timeElapsed += Time.deltaTime;
            yield return null;
        }

        transform.position = end;
        ReleasePole();
    }

    // --- POLE METHODS -------------------------------------------------------------------------------------------------

    private void GrabPole()
    {
        _isGrabbing = true;
        _lineRenderer.enabled = true;
        _rb.useGravity = true;
        _rb.linearVelocity = Vector3.zero;

        if (_currentPole.isSetPole)
        {
            StartCoroutine(PerformSetPoleSwing());
            return;
        }

        if (_joint == null)
            _joint = gameObject.AddComponent<SpringJoint>();

        _joint.autoConfigureConnectedAnchor = false;
        _joint.connectedAnchor = _currentPole.grabPoint.position;
        _joint.anchor = Vector3.zero;

        Vector3 midPoint = (transform.position + _currentPole.grabPoint.position) / 2f;
        transform.position = midPoint;

        float ropeLength = Vector3.Distance(transform.position, _currentPole.grabPoint.position);
        _joint.minDistance = ropeLength;
        _joint.maxDistance = ropeLength;

 
        _joint.spring = spring; 
        _joint.damper = damper; 

        _joint.enableCollision = true;

    }

    private void ReleasePole()
    {
        //making sure everything is turned off and the last pole touched is forgoten.
        _isGrabbing = false;
        _lineRenderer.enabled = false;

        if (_joint != null)
        {
            Destroy(_joint);
        }

        _rb.useGravity = true; 
        if (_currentPole.isSetPole) 
        { 
        _rb.linearVelocity = Vector3.zero;
        _rb.angularVelocity = Vector3.zero;
        //bug fixes where player velocity stacks if they hold direction while swinging
        }

    }

    private void HandleSwingInput()
    {
        if (_currentPole == null) return;

        Vector3 ropeDir = (_currentPole.grabPoint.position - transform.position).normalized;

        Vector3 input = new Vector3(Input.GetAxis("Horizontal"), 0f, Input.GetAxis("Vertical"));
        Vector3 inputDir = Camera.main.transform.TransformDirection(input);
        inputDir.y = 0f; 
        inputDir.Normalize();

        Vector3 swingForceDir = Vector3.ProjectOnPlane(inputDir, ropeDir).normalized;

        if (swingForceDir.sqrMagnitude > 0.01f)
        {
            _rb.AddForce(swingForceDir * swingForce, ForceMode.Force);
        }

        _rb.angularVelocity *= 0.95f;
    }

    // --- TRIGGERS ------------------------------------------------------------------------------------------

    private void OnTriggerEnter(Collider other)
    {
        var pole = other.GetComponentInParent<GrabbablePole>();

        if (pole != null)
        {
            if (other == pole.triggerCollider)
            {
                _currentPole = pole;
                _isReversing = false;
                _currentPole.ButtonPromptEnable();
            }
            else if (other == pole.returnTriggerCollider)
            {
                _currentPole = pole;
                _isReversing = true;
                _currentPole.ButtonPromptEnable();
            }
        }
    }

    private void OnTriggerExit(Collider other)
    {
        var pole = other.GetComponentInParent<GrabbablePole>();

        if (_currentPole != null && pole == _currentPole &&
            (other == _currentPole.triggerCollider || other == _currentPole.returnTriggerCollider))
        {
            if (!_isGrabbing)
            {
                _currentPole.ButtonPromptDisable();
                _currentPole = null;
            }
            else
            {
                _currentPole.ButtonPromptDisable();
            }
        }
    }
}