using UnityEngine;
using System.Collections;

public class DuckingEnemy : MonoBehaviour
{

    [Header("Enemy Stats")]
    [SerializeField] float rotationSpeed = 5f; // This is how fast the enemy rotates towards the player when its in range
    [SerializeField] float detectionRadius = 10f; // This is the radius in which the enemy will start following the player when entered
    [SerializeField] float ShootCooldown = 1f; // This is the time between shots when the enemy is shooting at the player
    [SerializeField] Transform firePoint; //Sets the location of the turrent 
    [SerializeField] float ShotPower; //How powerful the shot it fired


    [Header("Private Variables")]
    private Transform player; // The Players Transform
    private Rigidbody rb; // This is the Enemy's rigidbody
    private bool AimingAtPlayer = false;
    public ParticleSystem EnemyShot; // This is the particle system that will be used to show the enemy shooting at the player
    private float shootTimer = 0f;
    public GameObject projectilePrefab; //The projectile you want to shoot can be changed

    [Header("Ducking")]
    [SerializeField] float shootrange = 15f;
    [SerializeField] float duckrange = 3f;
    [SerializeField] float duckheight = -1f;
    [SerializeField] float duckspeed = 2f;
    private Vector3 orgiginalPosition;
    private bool isducked = false;



    void Start()
    {

        //-----------------------

        // Gets the players RigidBody, and the freezes its X and Z rotation in order to keep the enemy upright.

        rb = GetComponent<Rigidbody>();
        rb.constraints = RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ;

        if (firePoint == null)
        {
            Transform found = transform.Find("firepoint");
            if (found != null)
            {
                firePoint = found; //This is just ensuring that the firepoint is assigned to the prefab it should be anyways but is a extra protective step
            }

            else
            {
                Debug.Log("Firepoint on the static ranged enemy cannot be found please add a firepoint.");
            }
        }

        //-----------------------

        // This is used to find the player beforehand for ease of reuse for the designers
        // It finds the gameobject with the tag of Player, and if its not found it outputs
        // it to the debug log


        GameObject PlayerObj = GameObject.FindGameObjectWithTag("Player");
        if (PlayerObj != null)
        {
            player = PlayerObj.transform;
        }
        else
        {
            Debug.Log("Player Not Found :( ");
        }

        //-----------------------
        orgiginalPosition = transform.position;
    }

    void FixedUpdate()
    {
        if (player == null) return;

        float distanceToPlayer = Vector3.Distance(transform.position, player.position);

        if (distanceToPlayer <= duckrange)
        {
            if (!isducked) StartCoroutine(Duck());
            AimingAtPlayer = false;
            shootTimer = 0f;
            return;
        }

        if (isducked && distanceToPlayer > duckrange + 1f) // Add small buffer
        {
            StartCoroutine(Rise());
        }

        AimingAtPlayer = false;

        Collider[] hits = Physics.OverlapSphere(transform.position, detectionRadius);
        foreach (Collider hit in hits)
        {
            if (hit.CompareTag("Player"))
            {
                Vector3 eyePos = transform.position + Vector3.up * 1.5f;
                if (!Physics.Linecast(eyePos, player.position, out RaycastHit hitInfo) || hitInfo.collider.CompareTag("Player"))
                {
                    AimingAtPlayer = true;
                    break;
                }
            }
        }

        if (AimingAtPlayer && distanceToPlayer <= shootrange && !isducked)
        {
            FacePlayer();
            ShootTimer();
        }
        else
        {
            shootTimer = 0f;
        }
    }


    void FacePlayer()
    {
        //-----------------------

        Vector3 direction = player.position - transform.position; // gets the direction from the enemy to the player
        direction.y = 0; // Sets the Y component to 0 to keep the enemy upright

        //-----------------------

        if (direction != Vector3.zero) // Checks if the direction is not zero to avoid errors when looking at the player
        {
            Quaternion TargetRotation = Quaternion.LookRotation(direction); // Creates a target rotation based on the direction to the player
            transform.rotation = Quaternion.Slerp(transform.rotation, TargetRotation, Time.deltaTime * rotationSpeed); // Smoothly rotates the enemy towards the player using Slerp
        }

        //-----------------------
    }






    void ShootTimer()
    {
        shootTimer += Time.fixedDeltaTime; // Increments the shoot timer by the time since the last frame

        if (shootTimer >= ShootCooldown)
        {
            Shoot(); // Calls the Shoot function if the shoot timer is greater than or equal to the shoot cooldown
            shootTimer = 0f; // Resets the shoot timer
        }
    }


    void Shoot()
    {
        Debug.Log("Pew! Enemy shoots.");
        if (EnemyShot != null)
        {
            GameObject projectile = Instantiate(projectilePrefab, firePoint.position, firePoint.rotation);
            Rigidbody rb = projectile.GetComponent<Rigidbody>();
            if (rb != null)
            {
                rb.linearVelocity = firePoint.forward * ShotPower; //Perpells the bullet forwards
            }

            EnemyShot.Play(); //Plays the partical affects for the shooting
        }
    }





















    //-----------------------

    // This is used to draw the detection radius in the editor, and the patrol points if they are assigned.


    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, detectionRadius);


    }




    //-----------------------

    IEnumerator Duck()
    {
        isducked = true;
        Vector3 target = new Vector3(orgiginalPosition.x, orgiginalPosition.y + duckheight, orgiginalPosition.z);

        while (Vector3.Distance(transform.position, target) > 0.05f)
        {
            transform.position = Vector3.MoveTowards(transform.position, target, duckspeed * Time.deltaTime);
            yield return null;
        }
    }

    IEnumerator Rise()
    {
        isducked = false;
        while(Vector3.Distance(transform.position, orgiginalPosition) > 0.05f)
        {
            transform.position = Vector3.MoveTowards(transform.position, orgiginalPosition, duckspeed * Time.deltaTime);
            yield return null;
        }
    }

}

