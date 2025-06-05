// -----------------------------------------------------------------------------
// File: [PushPullBlock]
// Author: [Mikyle Yakub]
// Contributors: [Mikyle Yakub]
// Created: [05/06/25]
// Description: [A script to make objects push & pullable]
// 
// Unity Version: [6000.0.30f1]
// Project: [Lost Realms]
// 
// Date last modified: [05/06/25]
// Last modified by: [Mikyle Yakub]
//
// -----------------------------------------------------------------------------

using UnityEngine;

public class PushPullBlock : MonoBehaviour
{
    //[SerializeField] float z_Offset;
    //[SerializeField] float y_Offset;
    [SerializeField] float speedReduction;
    float cachedTurnSpeed;
    GameObject player;
    Player_Controller playerScript;
    bool isPushing;
    bool playerCol;
    Rigidbody rb;



    private void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    void Push()
    {
        if (isPushing == false)
        {
            rb.position = transform.position;
            playerScript._movementSpeed -= speedReduction;
            cachedTurnSpeed = playerScript._turnSpeed;
            playerScript._turnSpeed = 0;
            player.transform.rotation = Quaternion.RotateTowards(player.transform.rotation, Quaternion.identity, 360);
            player.transform.position = transform.position;
            transform.SetParent(player.transform);
            isPushing = true;
            //transform.position = new Vector3(player.transform.position.x, player.transform.position.y + y_Offset, player.transform.position.z + z_Offset);
        }
        else
        {
            playerScript._turnSpeed = cachedTurnSpeed;
            playerScript._movementSpeed += speedReduction;
            isPushing = false;
            this.transform.parent = null;
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") == true)
        {
            player = other.gameObject;
            playerScript = player.GetComponent<Player_Controller>();
            playerCol = true;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player") == true)
        {
            playerCol = false;
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.K) && playerCol == true || Input.GetKeyDown(KeyCode.K) && isPushing == true) 
        {
            Push();
        }

        if (isPushing == true)
        {
            //transform.localPosition = new Vector3(transform.parent.localPosition.x, transform.parent.localPosition.y, transform.localPosition.z);
            rb.position = transform.position;
            if (Vector3.Distance(transform.localPosition, transform.parent.localPosition) > 15)
            {
                transform.localPosition *= 0.9f;
            }

            if (Vector3.Distance(transform.localPosition, transform.parent.localPosition) < 2)
            {
                transform.localPosition *= 1.1f;
            }
        }
    }
}
