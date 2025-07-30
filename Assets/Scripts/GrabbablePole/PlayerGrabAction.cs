// -----------------------------------------------------------------------------
// File: PlayerGrabAction
// Author: Szymon N
// Contributors: Alex Costin, George Barrett
// Created: 02/06/2025
// Description: Allows the player to grab poles and swing on poles, set poles swing the player a set distance
// while regular poles allow the player to swing on them manually
// 
// Unity Version: 6000.0.50f1
// Project: [Lost Realms]
// 
<<<<<<< HEAD
// Date last modified: 14/07/2025
// Last modified by: Szymon N
//
=======
// Date last modified: 29/07/2025 
// Last modified by: Alex Costin 
//
// Contribution: [Alex Costin did sfx] 
>>>>>>> Production
// -----------------------------------------------------------------------------

using System.Collections;
using UnityEngine;
using FMODUnity;
public class PlayerGrabAction : MonoBehaviour
{

    public KeyCode grabKey = KeyCode.E;
    public float swingForce = 15f;
    [SerializeField, Tooltip("Elasticity of the rope")]
    public float spring = 200f;
    [SerializeField, Tooltip("Hardness of the rope")]
    public float damper = 20f;

    private GrabbablePole _currentPole;
    private bool _isGrabbing;
    private LineRenderer _lineRenderer;
    private Rigidbody _rb;
    private SpringJoint _joint;
    private bool _isReversing = false;

<<<<<<< HEAD

=======
    // sfx variables
    FallingSounds _fallingSounds;
>>>>>>> Production
    StudioEventEmitter _swingSound;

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
            HandleSwingInput();
        }
    }

    private void LateUpdate()
    {
        if (_isGrabbing && _currentPole != null)
        {
            _lineRenderer.SetPosition(0, transform.position);
            _lineRenderer.SetPosition(1, _currentPole.grabPoint.position);
        }
    }

    // ================ SET POLE METHODS ==============================================================================================

    private IEnumerator PerformSetPoleSwing()
    {
        float duration = 1f;
        float timeElapsed = 0f;

        Vector3 start = transform.position;
        Vector3 end = _isReversing ? _currentPole.returnEndLocation.position : _currentPole.setPoleEndLocation.position;

        Vector3 center = (_currentPole.grabPoint.position + start + end) / 3f;
        center += (_currentPole.useDownwardArc ? Vector3.down : Vector3.up) * 3f * _currentPole.swingAdjust;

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

    // =========== POLE METHODS ========================================================================================================

    private void GrabPole()
    {
        //line of sight check
        Vector3 start = transform.position + Vector3.up * 0.5f;
        Vector3 end = _currentPole.grabPoint.position;
        Vector3 dir = end - start;
        float distance = dir.magnitude;

        if (Physics.Raycast(start, dir.normalized, out RaycastHit hit, distance))
        {
            if (!hit.collider.transform.IsChildOf(_currentPole.transform) && hit.collider != _currentPole.grabPoint.GetComponent<Collider>())
            {

                Debug.Log("-GRAB BLOCKED-");
                return;
            }
        }

        //if grab isnt blocked then proceed
        _isGrabbing = true;
        _lineRenderer.enabled = true;
        _rb.useGravity = true;
        _rb.linearVelocity = Vector3.zero;
        //PlaySwingSound();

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

        Vector3 midpoint = (transform.position + _currentPole.grabPoint.position) * 0.5f;
        transform.position = midpoint;

        float halfDistance = Vector3.Distance(midpoint, _currentPole.grabPoint.position);
        _joint.maxDistance = halfDistance;
        _joint.minDistance = 0f;

        _joint.spring = spring;
        _joint.damper = damper;
        _joint.enableCollision = true;
        _joint.tolerance = 0f;
        _joint.enablePreprocessing = false;
    }

    private void ReleasePole()
    {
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
        }
        else
        {
            //momentum boost and temporary lower gravity
            Vector3 horizontalVel = new Vector3(_rb.linearVelocity.x, 0f, _rb.linearVelocity.z);
            float upwardBoost = 2f;
            _rb.linearVelocity = horizontalVel + Vector3.up * upwardBoost;

            StartCoroutine(TemporarilyReduceGravity());
        }
        _currentPole = null;
    }

    private IEnumerator TemporarilyReduceGravity()
    {
        var controller = GetComponent<Rigidbody_Player_Controller>();
        float originalGravity = controller.Gravity;

        controller.Gravity = 3f;
        yield return new WaitForSeconds(1.2f);
        controller.Gravity = originalGravity;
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

        _rb.angularVelocity *= 0.98f;
    }

<<<<<<< HEAD
=======


>>>>>>> Production
    // ===================== TRIGGERS ==========================================================================

    private void OnTriggerStay(Collider other)
    {
        var pole = other.GetComponentInParent<GrabbablePole>();

        _swingSound = other.GetComponentInParent<StudioEventEmitter>();



        if (pole != null)
        {
            if (other == pole.triggerCollider)
            {
                _currentPole = pole;
                _isReversing = false; ;
            }
            else if (other == pole.returnTriggerCollider)
            {
                _currentPole = pole;
                _isReversing = true;
            }
        }
    }

    private void OnTriggerExit(Collider other)
    {
        var pole = other.GetComponentInParent<GrabbablePole>();
        _swingSound = null;

        if (_currentPole != null && pole == _currentPole &&
            (other == _currentPole.triggerCollider || other == _currentPole.returnTriggerCollider))
        {

            if (!_isGrabbing)
            {
                _currentPole = null;
            }
        }
    }

<<<<<<< HEAD
    void PlaySwingSound() 
    {
        Debug.Log("swinging");
        //_swingSound.Play();
    }
=======
    // plays swing/attach sfx
    void PlaySwingSound()
    {
        if (_swingSound == null) { return; }
        _swingSound.Play();
    }


>>>>>>> Production
}