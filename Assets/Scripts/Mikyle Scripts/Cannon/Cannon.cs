// -----------------------------------------------------------------------------
// File: [Cannon]
// Author: [Mikyle Yakub]
// Contributors: [Mikyle Yakub]
// Created: [02/06/25]
// Description: [Pulls player to game object's position and then applies an impulse force on the player using the y axis. Manually activated]
// 
// Unity Version: [6000.0.50f1]
// Project: [Lost Realms]
// 
// Date last modified: [07/07/25]
// Last modified by: [Mikyle Yakub]
//
// -----------------------------------------------------------------------------

using System.Collections.Generic;
using UnityEngine;

public class TrackedCannonBall
{
    public GameObject BallObject;
    public CannonBall BallScript;
    public float BallSpeed;
    public float CurrentTime;
    public AnimationCurve EaseOutCurve;

    public TrackedCannonBall(GameObject ball, CannonBall ballScript, float speed, AnimationCurve easeOutCurve = null)
    {
        this.BallObject = ball;
        this.BallScript = ballScript;
        this.BallSpeed = speed;
        this.EaseOutCurve = easeOutCurve;
    }
}

public class Cannon : MonoBehaviour
{
    [SerializeField][Tooltip("How much to offset player from cannon, relative to cannon's position")] Vector3 positionOffset;
    [SerializeField] bool endlessFire;
    [SerializeField] bool easeOut;
    [SerializeField] AnimationCurve easeOutCurve;
    [Header("Player Variables")]
    
    GameObject ball;
    CannonBall ballScript;
    List<TrackedCannonBall> trackedBalls = new();
    bool launched = false, loaded = false;

    void FindNewCannonBall()
    {

        try
        {
            ball = transform.GetChild(0).gameObject;
            ballScript = ball.GetComponent<CannonBall>();
        }
        catch
        {
            Debug.Log("No more ammo left for cannon");
            ball = null;
            return;
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            if (ball == null) 
            {
                FindNewCannonBall();
            }
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if(other.gameObject == ball)
        {
            launched = false;
            FindNewCannonBall();
        }
    }

    public bool FireCannon()
    {
        if (ball == null) return false;
        if (!launched || loaded)
        {
            //Load up the cannon on first input
            if (!loaded)
            {
                loaded = true;
                ball.transform.rotation = transform.rotation;
                ball.transform.position = transform.position + transform.right * positionOffset.x + transform.up * positionOffset.y + transform.forward * positionOffset.z;
                return true;
            }

            //Fire the cannon on 2nd input
            ball.transform.parent = null;

            ballScript.Launched = true;

            trackedBalls.Add(new TrackedCannonBall(ball, ballScript, speed, easeOutCurve));
            launched = true;
            loaded = false;
            return true;
        }
        return false;
    }

    float speed;
    private void FixedUpdate()
    {
        foreach (TrackedCannonBall ball in trackedBalls)
        {
            ball.CurrentTime += Time.fixedDeltaTime;
            float eval = ball.EaseOutCurve.Evaluate(ball.CurrentTime);
            //Vector3 direction = transform.position - CannonTransform.position;
            Vector3 direction = transform.up * int.MaxValue;
            transform.position = Vector3.MoveTowards(ball.BallObject.transform.position, direction, ball.BallSpeed * eval * Time.fixedDeltaTime);
            //transform.Translate(new Vector3(0, direction.y * 0.01f, 0) * speed * Time.fixedDeltaTime);
        }
    }
}
