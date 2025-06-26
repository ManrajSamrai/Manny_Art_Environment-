// File: [PushPullBlock]
// Author: [Mikyle Yakub]
// Contributors: [Mikyle Yakub]
// Created: [05/06/25]
// Description: [A script to make objects push & pullable]
// 
// Unity Version: [6000.0.50f1]
// Project: [Lost Realms]
// 
// Date last modified: [23/06/25]
// Last modified by: [Mikyle Yakub]
//
// -----------------------------------------------------------------------------

using UnityEngine;
using System;
using System.Linq;

public class PushPullBlock : MonoBehaviour
{

    //Adjustables
    [Header("\n\nPlayer Adjustments\n\n")]
    [SerializeField] [Tooltip("Offset block from player while it is grabbed")] Vector3 blockOffset;
    [SerializeField] [Tooltip("Amount to reduce player's speed by while pushing/pulling")] float speedReduction;

    [Header("\n\nPush & Pull Adjustments\n\n")]
    //Working around limitations of serialize field (does not work with dictionaries & multi-dimensional arrays)
    [SerializeField][Tooltip("Objects you want to make push/pullable")] GameObject[] pushPullBlocks;
    [SerializeField] [Tooltip("Positions around which the constraints will be based\n\nMust be assigned corresponding to element # of push/pull block")] Transform[] transforms;
    [SerializeField][Tooltip("Points around which the block will be confined\n\nMust be assigned corresponding to element # of push/pull block")] Vector3[] positiveConstraints, negativeConstraints;

    //Storing Serialized Data
    Vector3 basedAroundPoint;
    Vector3 positiveConstraint, negativeConstraint;

    //Moveable variables
    GameObject moveable;
    Rigidbody moveableRB;
    float playerBlockDistance;

    //Player script variables
    Player_Controller playerScript;
    float cachedTurnSpeed;

    //Status Checks
    bool isPushing;
    bool moveableCol;


    private void Start()
    {
        //Ensuring there's a transform & constraint for every push/pull block
        if (transforms.Length < pushPullBlocks.Length || positiveConstraints.Length < pushPullBlocks.Length || negativeConstraints.Length < pushPullBlocks.Length)
        {
            throw new Exception("Every push/pull block must have a corresponding transform & positive/negative constraint");
        }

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

    bool doNotPush;
    private void OnTriggerEnter(Collider other)
    {
        if (pushPullBlocks.Contains(other.transform.parent.gameObject) == true && isPushing == false)
        {
            if (other.layerOverridePriority == 0) doNotPush = true;
            else doNotPush = false;

            moveable = other.transform.parent.gameObject;
            try
            {
                basedAroundPoint = transforms[Array.IndexOf(pushPullBlocks, moveable)].position;
            }
            catch (Exception e)
            {
                throw new Exception(e.Message + "\nLikely caused by unassigned transforms & push/pull blocks.");
            }
            positiveConstraint = positiveConstraints[Array.IndexOf(pushPullBlocks, moveable)];
            negativeConstraint = negativeConstraints[Array.IndexOf(pushPullBlocks, moveable)];
            moveableCol = true;
            moveableRB = moveable.GetComponent<Rigidbody>();
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (pushPullBlocks.Contains(other.transform.parent.gameObject) == true)
        {
            moveableCol = false;
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (moveableRB == null) return;

        //Apply confinements to block
        //Imagine a square within which the block is confined
        moveable.transform.position = new Vector3
        (
            Mathf.Clamp(moveableRB.transform.position.x, basedAroundPoint.x + negativeConstraint.x, basedAroundPoint.x + positiveConstraint.x),
            Mathf.Clamp(moveableRB.transform.position.y, basedAroundPoint.y + negativeConstraint.y, basedAroundPoint.y + positiveConstraint.y),
            Mathf.Clamp(moveableRB.transform.position.z, basedAroundPoint.z + negativeConstraint.z, basedAroundPoint.z + positiveConstraint.z)
        );

        playerBlockDistance = Vector3.Distance(moveableRB.transform.position, transform.position);
        if (playerBlockDistance > 10 && isPushing) Push();

        //Inputs
        if (Input.GetKeyDown(KeyCode.K) && moveableCol == true || Input.GetKeyDown(KeyCode.K) && isPushing == true)
        {
            Push();
        }
    }

    private void FixedUpdate()
    {
        if (moveableRB == null) return;
        //if (playerBlockDistance < 3.1f)    //Prevent player from clipping into block
        if (moveableCol && doNotPush == false)
        {
            moveableRB.constraints = RigidbodyConstraints.FreezeAll;
            //moveable.GetComponent<Collider>().enabled = false;
            //moveableRB.constraints &= ~RigidbodyConstraints.FreezePositionZ;
            //moveableRB.constraints &= ~RigidbodyConstraints.FreezePositionX;

            //Seek away from player on X & Z axes
            Vector3 direction = transform.position - moveableRB.position; // Find difference between player position & block position
            moveable.transform.Translate(new Vector3(direction.x * -0.01f, 0, direction.z * -0.01f) * 200 * Time.deltaTime); //Multiply the difference between the player's position & the block's
        }
        else
        {
            //moveable.GetComponent<Collider>().enabled = true;
            moveableRB.constraints &= ~RigidbodyConstraints.FreezePositionY;
        }
    }
}