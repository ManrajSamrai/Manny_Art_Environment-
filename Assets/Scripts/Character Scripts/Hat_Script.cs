using UnityEngine;

public class Hat_Script : MonoBehaviour
{
    // -----------------------------------------------------------------------------
    // File: [Hat_Script]
    // Author: [George Barrett]
    // Contributors: [George Barrett]
    // Created: [07/07/25]
    // Description: [Script to make player hat fall off]
    // 
    // Unity Version: [6000.0.50f1]
    // Project: [Lost Realms]
    // 
    // Date last modified: [09/07/25]
    // Last modified by: [George Barrett]
    //
    // -----------------------------------------------------------------------------

    [SerializeField]
    private float _hatDespawnTimer;
    private float _hatDespawnTime;

    private float _explosionForce = 250;
    private float _explosionRadius = 5;

    private bool _isHatDespawned;

    private Rigidbody rb;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void FixedUpdate()
    {
        if(_hatDespawnTime > 0)
        {
            _hatDespawnTime -= Time.deltaTime;
        }
        else if (_hatDespawnTime <= 0 && rb != null)
        {
            DespawnHat();
        }
    }

    /// <summary>
    /// Hat falls off player when damaged
    /// </summary>
    public void HatFallOff()
    {
        if(rb == null)
        {
            rb = gameObject.AddComponent<Rigidbody>();
        }        
        rb.AddExplosionForce(_explosionForce, transform.position, _explosionRadius);

        _hatDespawnTime = _hatDespawnTimer;
    }

    /// <summary>
    /// Check if hat has despawned or not
    /// </summary>
    public void CheckHatDespawn()
    {
        if(!_isHatDespawned) 
        {
            DespawnHat();
        }
    }

    private void DespawnHat()
    {
        Destroy(gameObject.GetComponent<Rigidbody>());
        rb = null;
        gameObject.SetActive(false);
        _isHatDespawned = true;
    }

    /// <summary>
    /// Respawns the hat ontop of the player
    /// </summary>
    public void RespawnHat()
    {
        _isHatDespawned = false;
        gameObject.SetActive(true);

        Vector3 pos = Vector3.zero;
        pos.y = 1;
        transform.localPosition = pos;

        Vector3 rot = Vector3.zero;
        transform.localEulerAngles = rot;
    }
}
