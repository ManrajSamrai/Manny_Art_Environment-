// File: [PushPullBlock]
// Author: [Mikyle Yakub]
// Contributors: [Mikyle Yakub]
// Created: [05/06/25]
// Description: [A script to make objects push & pullable]
// 
// Unity Version: [6000.0.50f1]
// Project: [Lost Realms]
// 
// Date last modified: [10/06/25]
// Last modified by: [Mikyle Yakub]
//
// -----------------------------------------------------------------------------

using NUnit.Framework;
using UnityEngine;

public class PushPullBlock : MonoBehaviour
{

    //Adjustables
    [SerializeField] Vector3 positiveConstraints, negativeConstraints, basedAroundPoint;
    [SerializeField] Vector3 blockOffset;
    [SerializeField] float speedReduction;

    //Moveable variables
    GameObject moveable;
    Rigidbody moveableRB;

    //Player script variables
    Player_Controller playerScript;
    float cachedTurnSpeed;

    Vector3 initialPosition;
    bool isPushing;
    bool moveableCol;


    private void Start()
    {
        initialPosition = basedAroundPoint;
        playerScript = gameObject.GetComponent<Player_Controller>();
    }

    void Push()
    {
        if (isPushing == false) //This triggers when the player grabs the block
        {
            moveableRB.useGravity = false;

            //Reduce player speed & turn speed
            playerScript._movementSpeed -= speedReduction;
            cachedTurnSpeed = playerScript._turnSpeed;
            playerScript._turnSpeed = 0;

            //transform.position = moveableRB.transform.position;
            //initialPosition = transform.position;
            transform.rotation = Quaternion.RotateTowards(transform.rotation, new Quaternion(transform.rotation.x, transform.rotation.y, moveable.transform.rotation.z, transform.rotation.w), 360);    //Rotate player towards moveable's Z direction
            moveable.transform.SetParent(transform);
            moveableRB.transform.localPosition = blockOffset; //Offsets the moveable from the player to prevent clipping
            isPushing = true;
        }
        else //This triggers when the player lets go of the block
        {
            moveableRB.useGravity = true;

            //Set player speed & turn speed back to normal
            playerScript._turnSpeed = cachedTurnSpeed;
            playerScript._movementSpeed += speedReduction;

            isPushing = false;
            moveable.transform.parent = null;
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Movable") == true)
        {
            moveable = other.transform.parent.gameObject;
            moveableCol = true;
            moveableRB = moveable.GetComponent<Rigidbody>();
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Movable") == true)
        {
            moveableCol = false;
        }
    }

    Vector3 CalculateNewPos(float modifier)
    {
        return new Vector3(0, 0, moveable.transform.localPosition.z * modifier);
    }

    // Update is called once per frame
    void Update()
    {
        //Inputs
        if (Input.GetKeyDown(KeyCode.K) && moveableCol == true || Input.GetKeyDown(KeyCode.K) && isPushing == true)
        {
            Push();
        }

        //Dynamically adjust position of block based on distance from player

/*        if (isPushing == true)
        {
            //transform.localPosition = new Vector3(transform.parent.localPosition.x, transform.parent.localPosition.y, transform.localPosition.z);
            moveableRB.position = moveable.transform.position;
            if (moveable.transform.localPosition.z - transform.localPosition.z > 20)
            {
                moveable.transform.localPosition = CalculateNewPos(0.9f);
            }

            if (moveable.transform.localPosition.z - transform.localPosition.z < 10)
            {
                moveable.transform.localPosition = CalculateNewPos(1.1f);
            }
        }*/
    }

    void CheckThresholds(float axisCurrentPosition, float axisInitialPosition, Vector3 newVector, bool isPositiveThreshold)
    {
        switch(isPositiveThreshold)
        {
            case true:
                if (axisCurrentPosition > axisInitialPosition + 1)
                {
                    transform.position = newVector;
                }
                break;

            case false:
                if (axisCurrentPosition < axisInitialPosition - 1)
                {
                    transform.position = newVector;
                }
                break;
        }
    }

    private void FixedUpdate()
    {
        //Positive & negative thresholds applied while player is grabbing the moveable block
        //Imagine a square within which the player is confined
        if(isPushing == true)
        {
            transform.position = new Vector3
                (
                    Mathf.Clamp(transform.position.x, initialPosition.x + negativeConstraints.x, initialPosition.x + positiveConstraints.x),
                    Mathf.Clamp(transform.position.y, initialPosition.y + negativeConstraints.y, initialPosition.y + positiveConstraints.y),
                    Mathf.Clamp(transform.position.z, initialPosition.z + negativeConstraints.z, initialPosition.z + positiveConstraints.z)
                );

/*            //X axis
            CheckThresholds(transform.position.x, initialPosition.x, new Vector3(initialPosition.x + 1, transform.position.y, transform.position.z), true);
            CheckThresholds(transform.position.x, initialPosition.x, new Vector3(initialPosition.x - 1, transform.position.y, transform.position.z), false);

            //Y axis
            CheckThresholds(transform.position.y, initialPosition.y, new Vector3(transform.position.x, initialPosition.y + 1, transform.position.z), true);
            CheckThresholds(transform.position.y, initialPosition.y, new Vector3(transform.position.x, initialPosition.y - 1, transform.position.z), false);

            //Z axis
            CheckThresholds(transform.position.z, initialPosition.z, new Vector3(transform.position.x, transform.position.y, initialPosition.z + 1), true);
            CheckThresholds(transform.position.z, initialPosition.z, new Vector3(transform.position.x, transform.position.y, initialPosition.z - 1), false);*/
        }
    }
}