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
    public float jumpHeight = 2f;
    public float jumpSpeed = 5f;
    public float sinkSpeed = 1f;
    public float waitTime = 2f;

    private Vector3 startPos;
    private Vector3 jumpPos;
    private float timer;
    private enum State { Idle, JumpingUp, SinkingDown }
    private State currentState;

    void Start()
    {
        startPos = transform.position;
        jumpPos = startPos + Vector3.up * jumpHeight;
        timer = waitTime;
        currentState = State.Idle;
    }

    void Update()
    {
        switch (currentState)
        {
            case State.Idle:
                timer -= Time.deltaTime;
                if (timer <= 0)
                {
                    currentState = State.JumpingUp;
                }
                break;

            case State.JumpingUp:
                transform.position = Vector3.MoveTowards(transform.position, jumpPos, jumpSpeed * Time.deltaTime);
                if (Vector3.Distance(transform.position, jumpPos) < 0.01f)
                {
                    currentState = State.SinkingDown;
                }
                break;

            case State.SinkingDown:
                transform.position = Vector3.MoveTowards(transform.position, startPos, sinkSpeed * Time.deltaTime);
                if (Vector3.Distance(transform.position, startPos) < 0.01f)
                {
                    currentState = State.Idle;
                    timer = waitTime;
                }
                break;
        }
    }
}
