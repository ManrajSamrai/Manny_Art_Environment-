// -----------------------------------------------------------------------------
// File: [Cannon]
// Author: [Mikyle Yakub]
// Contributors: [Mikyle Yakub]
// Created: [02/06/25]
// Description: [Shoots cannon balls out the y axis of the gameobject]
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
    public GameObject BallObject {  get; private set; }
    public CannonBall BallScript {  get; private set; }
    public float BallSpeed {  get; private set; }
    public AnimationCurve EaseOutCurve { get; private set; }
    public float CurrentTime { get; set; }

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

    [Header("Cannon Ball Physics")]
    [SerializeField] float speed;
    [SerializeField] float speedDeletionThreshold, distanceDeletionThreshold;
    [SerializeField] bool easeOut;
    [SerializeField] AnimationCurve easeOutCurve;

    [Header("Endless Fire Options")]
    [SerializeField] bool endlessFire;
    [SerializeField] GameObject cannonBall;
    [SerializeField] float interval;
    [SerializeField][Tooltip("Set to -1 for infinite ammo")] int ammo;

    float timer;

    GameObject ball;
    CannonBall ballScript;
    List<TrackedCannonBall> trackedBalls = new();
    bool launched = false, loaded = false;

    private void Start()
    {
        timer = Time.time + interval;
    }

    void FindNewCannonBall()
    {
        if (endlessFire && ammo != 0)
        {
            Instantiate(cannonBall).transform.parent = transform;
            ammo--;
        }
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
        if (other.gameObject.CompareTag("Player") && !endlessFire)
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
            LaunchTasks();
        }
    }

    void LaunchTasks()
    {
        launched = false;
        FindNewCannonBall();
    }

    public bool FireCannon()
    {
        if (ball == null && endlessFire) throw new System.Exception("ball is null");
        if (ball == null) return false;
        if (!launched || loaded)
        {
            //Load up the cannon on first input
            if (!loaded)
            {
                loaded = true;
                ball.transform.rotation = transform.rotation;
                ball.transform.position = transform.position + transform.right * positionOffset.x + transform.up * positionOffset.y + transform.forward * positionOffset.z;
                if(!endlessFire) return true;
            }

            //Fire the cannon on 2nd input
            ball.transform.parent = null;

            ballScript.Launched = true;

            if (!ballScript.UseCustomProperties) trackedBalls.Add(new TrackedCannonBall(ball, ballScript, speed, easeOutCurve));
            else trackedBalls.Add(new TrackedCannonBall(ball, ballScript, ballScript.Speed, ballScript.EaseOutCurve));
            launched = true;
            loaded = false;
            return true;
        }
        return false;
    }

    private void Update()
    {
        if (endlessFire && Time.time > timer && ammo != 0) 
        {
            timer = Time.time + interval;
            LaunchTasks();
            FireCannon();
        }
    }

    private void FixedUpdate()
    {
        for (int i = 0; i < trackedBalls.Count; i++)
        {
            TrackedCannonBall ball = trackedBalls[i];
            ball.CurrentTime += Time.fixedDeltaTime;
            float eval = easeOut ? ball.EaseOutCurve.Evaluate(ball.CurrentTime) : 1;
            //Vector3 direction = transform.position - CannonTransform.position;
            Vector3 direction = transform.up * int.MaxValue;
            float targetSpeed = ball.BallSpeed * eval * Time.fixedDeltaTime;
            ball.BallObject.transform.position = Vector3.MoveTowards(ball.BallObject.transform.position, direction, targetSpeed);
            //transform.Translate(new Vector3(0, direction.y * 0.01f, 0) * speed * Time.fixedDeltaTime);

            if (targetSpeed < speedDeletionThreshold || Vector3.Distance(ball.BallObject.transform.position, transform.position) > distanceDeletionThreshold)
            {
                trackedBalls.Remove(ball);
                Destroy(ball.BallObject);
            }
        }
    }
}
