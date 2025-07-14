using UnityEngine;

// -----------------------------------------------------------------------------
// File: [Hat_Pickup]
// Author: [George Barrett]
// Contributors: [George Barrett]
// Created: [09/07/25]
// Description: [Hat pickup object, gives player hat back]
// 
// Unity Version: [6000.0.50f1]
// Project: [Lost Realms]
// 
// Date last modified: [09/07/25]
// Last modified by: [George Barrett]
//
// -----------------------------------------------------------------------------

public class Hat_Pickup : MonoBehaviour
{


    private void OnCollisionEnter(Collision collision)
    {
        if(collision.gameObject.tag == "Player")
        {
            if(collision.gameObject.GetComponent<Player_Health>().CheckHatState())
            {
                gameObject.SetActive(false);
            }
        }
    }

}
