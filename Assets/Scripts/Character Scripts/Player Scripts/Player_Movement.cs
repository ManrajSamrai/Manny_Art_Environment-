using UnityEngine;

public class Player_Movement : MonoBehaviour
{
    // -----------------------------------------------------------------------------
    // File: [Player_Movement]
    // Author: [Ethan Cherrington]
    // Contributors: [Ethan Cherrington]
    // Created: [30/05/25]
    // Description: [Super basic player movement for testing other gameplay mechanics.]
    // 
    // Unity Version: [6000.0.37f1]
    // Project: [Lost Realms]
    // 
    // Date last modified: [30/05/25]
    // Last modified by: [Ethan Cherrington]
    //
    // -----------------------------------------------------------------------------

    Rigidbody _rb;
    private float _movementSpeed = 5f;
    private float _turnSpeed = 360f;
    private Vector3 _input;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

        _rb = GetComponent<Rigidbody>();

    }

    // Update is called once per frame
    void Update()
    {

        GetInputs();
        ChangeDirection();

    }

    private void FixedUpdate()
    {

        MovePlayer();

    }

    private void GetInputs()
    {

        _input = new Vector3(Input.GetAxisRaw("Horizontal"), 0, Input.GetAxisRaw("Vertical"));

    }

    private void MovePlayer()
    {

        _rb.MovePosition(transform.position + transform.forward * _input.normalized.magnitude * _movementSpeed * Time.deltaTime);

    }

    private void ChangeDirection()
    {

        if (_input == Vector3.zero)
        {

            return;

        }

        var rot = Quaternion.LookRotation(_input.ToIso(), Vector3.up);
        transform.rotation = Quaternion.RotateTowards(transform.rotation, rot, _turnSpeed * Time.deltaTime);

    }

}

public static class Helpers
{

    private static Matrix4x4 _isoMatrix = Matrix4x4.Rotate(Quaternion.Euler(0, 45, 0));
    public static Vector3 ToIso(this Vector3 _input) => _isoMatrix.MultiplyPoint3x4(_input);

}
