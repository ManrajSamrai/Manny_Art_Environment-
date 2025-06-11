using UnityEngine;

public class MudScript : MonoBehaviour
{
    private Rigidbody_Player_Controller playercontroller;
    [Range(15f, 40f)]public int mudthickness; // The factor by which the player's speed is reduced in the mud
    public string targetObject = "Player"; // The name of the target object to check for collision
    private float previousSpeed; // Variable to store the previous speed of the player

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        GetComponent<Rigidbody_Player_Controller>();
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
                Rigidbody_Player_Controller playercontroller = target.GetComponent<Rigidbody_Player_Controller>();

                if (playercontroller != null)
                {
                    previousSpeed = playercontroller.MovingDrag; // Store the previous speed before changing it

                    playercontroller.MovingDrag = mudthickness; // Example: Reduce player speed by half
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
                Rigidbody_Player_Controller playercontroller = target.GetComponent<Rigidbody_Player_Controller>();

                if (playercontroller != null)
                {

                    


                    playercontroller.MovingDrag = previousSpeed; // Example: Reduce player speed by half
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

