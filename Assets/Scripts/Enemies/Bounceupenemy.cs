// -----------------------------------------------------------------------------
// File: BurrowingEnemy
// Author: Scott Tinsley
// Contributors: [Everyone who's made modifications to this script]
//
// - Scott Tinsley
//
// Created: 18/06/2025
//
// Description: I want this enemy to appear out the ground and attack or trap the player.
// 
// Unity Version: [6000.0.50f1 Hopefully this is the version you're on]
// Project: [Lost Realms]
// 
// Date last modified: [The date the last changes were made to this script, again in DD/MM/YY format]
//  18/06/2025 
//
//
// Last modified by: [If you're the last person to modify this script, put your name here and update the date above.]
//
// - Scott tinsley


using UnityEngine;

public class BurrowingEnemy : MonoBehaviour
{
    public float jumpHeight = 2f; //How high the enmy jumps
    public float jumpSpeed = 5f; //How fast it reaches the hight
    public float sinkSpeed = 1f; //How fast it retracts back down
    public float waitTime = 2f; //How long before it attacks again

    private Vector3 startPos; //Original position variable
    private Vector3 jumpPos; //Targeted position for once it attacks
    private float timer;
    private enum State { Idle, JumpingUp, SinkingDown }
    private State currentState;

    void Start()
    {
        startPos = transform.position;
        jumpPos = startPos + Vector3.up * jumpHeight;
        timer = waitTime;
        currentState = State.Idle; //Waits in idle underground
    }

    void Update()
    {
        switch (currentState)
        {
            case State.Idle: //Idle state no timer started and no movement
                timer -= Time.deltaTime;
                if (timer <= 0)
                {
                    currentState = State.JumpingUp;
                }
                break;

            case State.JumpingUp: //Jump up towards jump position
                transform.position = Vector3.MoveTowards(transform.position, jumpPos, jumpSpeed * Time.deltaTime);
                if (Vector3.Distance(transform.position, jumpPos) < 0.01f) //Once it reaches max hight start sinking down state
                {
                    currentState = State.SinkingDown;
                }
                break;

            case State.SinkingDown: //Gose back to the original position
                transform.position = Vector3.MoveTowards(transform.position, startPos, sinkSpeed * Time.deltaTime);
                if (Vector3.Distance(transform.position, startPos) < 0.01f) //When its back to normal position go idle again and reset timer
                {
                    currentState = State.Idle;
                    timer = waitTime;
                }
                break;
        }
    }
}
