using UnityEngine;

// -----------------------------------------------------------------------------
// File: [PushPullBlock]
// Author: [Alex Costin]
// Contributors: [Alex Costin]
// Created: [06/06/25]
// Description: [A script to make objects push & pullable after an input is within proximity of a specific object]
// 
// Unity Version: [6000.0.30f1]
// Project: [Lost Realms]
// 
// Date last modified: [06/06/25]
// Last modified by: [Alex Costin]
//
// -----------------------------------------------------------------------------
public class PushPullAbility : MonoBehaviour
{
     Player_Controller playerController;
    [SerializeField] GameObject _movableBlock;
    [Range(1,10)][SerializeField] float _speedModifier;
    [HideInInspector] public bool BlockGrab = false;
    float baseTurnSpeed;

    

    void Awake()
    {
        playerController = GetComponent<Player_Controller>();
        baseTurnSpeed = playerController._turnSpeed;
    }
    void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Movable"))
        {
            BlockGrab = true;
        }
    }



    // Update is called once per frame
    void Update()
    {
        if (BlockGrab == true && Input.GetKeyDown(KeyCode.K))
        {

            _movableBlock.transform.SetParent(gameObject.transform, true);
            playerController._movementSpeed /= _speedModifier; 
            playerController._turnSpeed = 0;
            BlockGrab = false;



        }

        if (BlockGrab == false && Input.GetKeyDown(KeyCode.L))
        {

            _movableBlock.transform.SetParent(null);
            playerController._movementSpeed *= _speedModifier;
            playerController._turnSpeed = baseTurnSpeed;



        }


    }
}
