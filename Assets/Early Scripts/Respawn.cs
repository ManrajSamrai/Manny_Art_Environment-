using UnityEngine;
using UnityEngine.Rendering;

public class Respawn : MonoBehaviour
{
    // -----------------------------------------------------------------------------
    // File: [Respawn]
    // Author: [Alex Costin]
    // Contributors: [Alex Costin]
    // Created: [31/05/25]
    // Description: [this creates a death trap for the player to respawn and for the cube key to be destroyed allowing another one to be instantiated]
    // 
    // Unity Version: [6000.0.37f1]
    // Project: [Lost Realms]
    // 
    // Date last modified: [31/05/25]
    // Last modified by: [Alex Costin]
    //
    // -----------------------------------------------------------------------------
    [HideInInspector] public bool CubeInScene = false;
    [SerializeField] Transform _respawnPoint;

    void Start() 
    {
        Debug.Log(CubeInScene);

    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player")) 
        {
            collision.gameObject.transform.position = _respawnPoint.position;
        }
        else if (collision.gameObject.CompareTag("Pass"))
        {
            Destroy(collision.gameObject);
            CubeInScene = false;
        }
    }


}
