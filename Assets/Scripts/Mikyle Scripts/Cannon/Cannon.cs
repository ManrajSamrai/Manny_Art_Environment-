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
// Date last modified: [11/07/25]
// Last modified by: [Mikyle Yakub]
//
// -----------------------------------------------------------------------------

using System;
using System.Collections.Generic;
using LostRealms.Level;
using LostRealms.Player;
using UnityEngine;

abstract class TrackedCannonBallConfig
{
    public GameObject BallObject { get; protected set; }
    public bool MarkedForDeletion { get; protected set; }

    protected CannonBall BallScript { get; set; }
    protected float BallSpeed { get; set; }
    protected AnimationCurve EaseOutCurve { get; set; }
    protected Vector3 Direction { get; set; }
    protected float SpeedDeletion { get; set; }
    protected float DistanceDeletion { get; set; }

    protected float currentTime;
    protected Vector3 directionPoint;

    public abstract void Update();
}

class TrackedCannonBall : TrackedCannonBallConfig
{

    public TrackedCannonBall(GameObject ball, CannonBall ballScript, float speed, Vector3 direction, float speedDeletion, float distanceDeletion, AnimationCurve easeOutCurve = null)
    {
        BallObject = ball;
        BallScript = ballScript;
        BallSpeed = speed;
        EaseOutCurve = easeOutCurve;
        Direction = direction;
        SpeedDeletion = speedDeletion;
        DistanceDeletion = distanceDeletion;
        MarkedForDeletion = false;
        directionPoint = direction * int.MaxValue;
    }

    public override void Update()
    {
        currentTime += Time.fixedDeltaTime;
        float eval = EaseOutCurve != null ? EaseOutCurve.Evaluate(currentTime) : 1;
        float targetSpeed = BallSpeed * eval * Time.fixedDeltaTime;
        BallObject.transform.position = Vector3.MoveTowards(BallObject.transform.position, directionPoint, targetSpeed);

        if (targetSpeed < SpeedDeletion || Vector3.Distance(BallObject.transform.position, Direction) > DistanceDeletion)
        {
            MarkedForDeletion = true;
        }
    }
}

public class Cannon : MonoBehaviour, IInteractable
{
    [SerializeField] bool canBeLoaded;
    [SerializeField][Tooltip("How much to offset player from cannon, relative to cannon's position")] Vector3 positionOffset;

    [Header("Cannon Ball Physics")]
    [SerializeField] float speed;
    [SerializeField][Tooltip("Speed at which the ball will be deleted")] float speedDeletionThreshold;
    [SerializeField][Tooltip("Distance from the cannon, the ball can travel before it is deleted")] float distanceDeletionThreshold;
    [SerializeField] int maxTrackedCannonBalls;
    [SerializeField] bool easeOut;
    [SerializeField] AnimationCurve easeOutCurve;

    [Header("Endless Fire Options")]
    [SerializeField][Tooltip("Set to true for endless fire options to take effect")] bool endlessFire;
    [SerializeField] GameObject cannonBall;
    [SerializeField] float interval;
    [SerializeField][Tooltip("Set to -1 for infinite ammo")] int ammo;

    float timer;
    [HideInInspector] public bool Fired;

    GameObject ball;
    CannonBall ballScript;
    List<TrackedCannonBall> trackedBalls = new();
    bool launched = false, loaded = false;

    private void Start()
    {
        timer = Time.time + interval;
        if (maxTrackedCannonBalls < 1) throw new Exception("Invalid max tracked cannon balls specified: " + maxTrackedCannonBalls.ToString() + "\nValue must be greater than 0");
        if (interval <= 0) throw new Exception("Invalid interval specified: " + interval.ToString() + "\nValue must be greater than 0");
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

    public void Interact(Player_item_Handler player)
    {
        if (!canBeLoaded || launched || endlessFire)
        {
            Fired = false;
            Debug.Log("Goodbye");
            return;
        }

        CannonBall ball;
        if((ball = player.gameObject.GetComponentInChildren<CannonBall>()) != null && !loaded)
        {
            ball.transform.parent = transform;
            player.DropItem();
            FindNewCannonBall();
            Fired = FireCannon();
        }
        else
        {
            FindNewCannonBall();
            Debug.Log(ball);
            Fired = FireCannon();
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
        Debug.Log(other.gameObject == ball);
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

            if (!ballScript.UseCustomProperties) trackedBalls.Add(new TrackedCannonBall(ball, ballScript, speed, transform.up, speedDeletionThreshold, distanceDeletionThreshold, easeOut ? easeOutCurve : null));
            else trackedBalls.Add(new TrackedCannonBall(ball, ballScript, ballScript.Speed, transform.up, speedDeletionThreshold, distanceDeletionThreshold, easeOut ? ballScript.EaseOutCurve : null));
            //launched = true;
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

    void RemoveTrackedBall(int index)
    {
        Destroy(trackedBalls[index].BallObject);
        trackedBalls.RemoveAt(index);
    }

    private void FixedUpdate()
    {
        for (int i = 0; i < trackedBalls.Count; i++)
        {
            trackedBalls[i].Update();

            if (trackedBalls[i].MarkedForDeletion == true)
            {
                RemoveTrackedBall(i);
            }

            if (trackedBalls.Count > maxTrackedCannonBalls) RemoveTrackedBall(0);
        }
    }
}
