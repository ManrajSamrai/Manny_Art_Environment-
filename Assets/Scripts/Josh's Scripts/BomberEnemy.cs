using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BomberEnemy : MonoBehaviour
{
    [Header("Enemy Stats")]
    public float moveSpeed = 5f;
    public float rotationSpeed = 5f;
    public GameObject bombPrefab; // Assign the bomb prefab in the inspector
    

    [Header("Patrol Stats")]
    public Transform[] PatrolPoints;
    private int CurrentPatrolIndex = 0;

    [Header("Floating Settings")]
    public float minHeight = 5f;
    public float groundCheckDistance = 5f;

    [Header("Private Variables")]
    private Rigidbody rb;
    public Transform bombSpawn;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.useGravity = false;
        rb.constraints = RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ;

        if (PatrolPoints.Length == 0)
        {
            Debug.LogWarning("No Patrol Points Assigned :(");
        }
    }

    void FixedUpdate()
    {
        Patrol();
    }

    public void Patrol()
    {
        if (PatrolPoints.Length == 0) return;

        Transform patrolTarget = PatrolPoints[CurrentPatrolIndex];

        if (Vector3.Distance(transform.position, patrolTarget.position) < 0.5f)
            CurrentPatrolIndex = (CurrentPatrolIndex + 1) % PatrolPoints.Length;

        MoveTowards(patrolTarget.position);
    }

    public void MoveTowards(Vector3 target)
    {
        Vector3 direction = (target - transform.position).normalized;

        if (Physics.Raycast(transform.position, Vector3.down, out RaycastHit hit, groundCheckDistance))
        {
            float distanceToGround = hit.distance;
            if (distanceToGround < minHeight && direction.y < 0)
            {
                direction.y = 0.5f;
            }
        }

        rb.linearVelocity = direction * moveSpeed;

        FaceDirection(direction);
    }

    public void FaceDirection(Vector3 direction)
    {
        if (direction != Vector3.zero)
        {
            Quaternion TargetRotation = Quaternion.LookRotation(direction, Vector3.up);
            rb.rotation = Quaternion.Slerp(rb.rotation, TargetRotation, Time.fixedDeltaTime * rotationSpeed);
        }
    }

    public void DropBomb()
    {
        Quaternion rotation = Quaternion.Euler(0f, 0f, 0f);

        Instantiate(bombPrefab, bombSpawn.position, rotation );
        Debug.Log("Bomb Dropped!");
        // Instantiate bomb prefab, set its position, and apply force if needed
    }

    void OnDrawGizmosSelected()
    {
        if (PatrolPoints != null)
        {
            Gizmos.color = Color.green;
            foreach (Transform point in PatrolPoints)
            {
                if (point != null)
                    Gizmos.DrawWireSphere(point.position, 0.3f);
            }
        }

        Gizmos.color = Color.yellow;
        Gizmos.DrawLine(transform.position, transform.position + Vector3.down * groundCheckDistance);
    }
}
