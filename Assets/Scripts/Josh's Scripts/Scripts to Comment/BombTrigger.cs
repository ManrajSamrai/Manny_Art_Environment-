using UnityEngine;

public class BombTrigger : MonoBehaviour
{
    private BomberEnemy EnemyScript;
    private bool IsDropping = false; // Set this to true when you want the enemy to drop a bomb

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }


    private void OnTriggerEnter(Collider other)
    {

        GameObject bomberEnemy = other.gameObject;

        if (other.CompareTag("BomberEnemy") && !IsDropping)
        {

            IsDropping = true; // Prevent multiple triggers

            EnemyScript = bomberEnemy.GetComponent<BomberEnemy>();

            EnemyScript.DropBomb();

            // Trigger the bomb explosion logic here
            Debug.Log("Bomb triggered by player!");
            // You can add explosion effects, damage logic, etc. here
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("BomberEnemy"))
        {
            IsDropping = false; // Reset the flag when the enemy exits the trigger
        }
    }
}

