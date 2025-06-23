using UnityEngine;

public class TestPatrol : MonoBehaviour
{


    public float searchRadius = 15f;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.P)) // Press 'P' to trigger patrol call
        {
            Collider[] hits = Physics.OverlapSphere(transform.position, searchRadius);

            foreach (Collider hit in hits)
            {
                if (hit.gameObject == this.gameObject || hit.CompareTag("Player"))
                    continue;

                RollingEnemy enemy = hit.GetComponent<RollingEnemy>();

                if (enemy != null)
                {
                    enemy.overrideToPatrol = true;
                    Debug.Log("Called Patrol on: " + hit.name);
                    break; // Only call on the first found enemy
                }
            }
        }
    }

}
