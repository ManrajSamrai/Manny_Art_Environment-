// File: [PushPullBlock]
// Author: [Mikyle Yakub]
// Contributors: [Mikyle Yakub]
// Created: [05/06/25]
// Description: [A script to make objects push & pullable]
// 
// Unity Version: [6000.0.30f1]
// Project: [Lost Realms]
// 
// Date last modified: [09/06/25]
// Last modified by: [Mikyle Yakub]
//
// -----------------------------------------------------------------------------

using UnityEngine;

public class PushPullBlock : MonoBehaviour
{

    //Adjustables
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
            initialPosition = transform.position;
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

    void CheckThresholds(float input, float input2, float input3)
    {
        if (input > initialPosition.z + 1 && isPushing == true)
        {
            transform.position = new Vector3(transform.position.x, transform.position.y, initialPosition.z + 1);
        }
        else if (transform.position.y < initialPosition.y - 1 && isPushing == true)
        {
            transform.position = new Vector3(transform.position.x, transform.position.y, initialPosition.z - 1);
        }

        if (transform.position.z > initialPosition.z + 1 && isPushing == true)
        {
            transform.position = new Vector3(transform.position.x, transform.position.y, initialPosition.z + 1);
        }
        else if (transform.position.z < initialPosition.z - 1 && isPushing == true)
        {
            transform.position = new Vector3(transform.position.x, transform.position.y, initialPosition.z - 1);
        }
    }

    private void FixedUpdate()
    {
        CheckThresholds();
    }
}