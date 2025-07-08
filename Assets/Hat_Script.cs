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
    // Date last modified: [07/07/25]
    // Last modified by: [George Barrett]
    //
    // -----------------------------------------------------------------------------

    [SerializeField]
    private float _hatDespawnTimer;
    [SerializeField]
    private float _hatDespawnTime;

    [SerializeField]
    private float _explosionForce;
    [SerializeField]
    private float _explosionRadius;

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

    public void HatFallOff()
    {
        if(rb == null)
        {
            rb = gameObject.AddComponent<Rigidbody>();
        }        
        rb.AddExplosionForce(_explosionForce, transform.position, _explosionRadius);

        _hatDespawnTime = _hatDespawnTimer;
    }

    private void DespawnHat()
    {
        Destroy(gameObject);
    }
}
