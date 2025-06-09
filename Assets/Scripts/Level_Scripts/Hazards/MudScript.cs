using UnityEngine;

public class MudScript : MonoBehaviour
{
    private Player_Controller playercontroller;
    public float mudthickness = 0.5f; // The factor by which the player's speed is reduced in the mud
    public string targetObject = "Player"; // The name of the target object to check for collision
    private float previousSpeed; // Variable to store the previous speed of the player

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        GetComponent<Player_Controller>();
    }

    // Update is called once per frame
    void Update()
    {

    }


    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            GameObject target = GameObject.Find(targetObject);


            if (target != null)
            {
                Player_Controller playercontroller = target.GetComponent<Player_Controller>();

                if (playercontroller != null)
                {
                    previousSpeed = playercontroller._movementSpeed; // Store the previous speed before changing it

                    playercontroller._movementSpeed *= mudthickness; // Example: Reduce player speed by half
                }
                else
                {
                    Debug.LogWarning("Target object not found: " + targetObject);
                    return;
                }


            }
        }

        
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            GameObject target = GameObject.Find(targetObject);


            if (target != null)
            {
                Player_Controller playercontroller = target.GetComponent<Player_Controller>();

                if (playercontroller != null)
                {

                    


                    playercontroller._movementSpeed = previousSpeed; // Example: Reduce player speed by half
                }
                else
                {
                    Debug.LogWarning("Target object not found: " + targetObject);
                    return;
                }



            }
        }
    }
}

