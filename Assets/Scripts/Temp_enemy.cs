using UnityEngine;

public class Temp_enemy : MonoBehaviour
{
    // -----------------------------------------------------------------------------
    // File: [Temp_enemy]
    // Author: [George Barrett]
    // Contributors: [George Barrett]
    // Created: [30/06/25]
    // Description: [Temp script to cause damage to player]
    // 
    // Unity Version: [6000.0.50f1]
    // Project: [Lost Realms]
    // 
    // Date last modified: [30/06/25]
    // Last modified by: [George Barrett]
    //
    // -----------------------------------------------------------------------------

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnCollisionEnter(Collision collision)
    {
        if(collision.gameObject.tag == "Player")
        {
            collision.gameObject.GetComponent<Player_Health>().PlayerTakeDamage();
        }
    }
}
