using System.Collections;
using UnityEngine;

public class Hat_Script : MonoBehaviour
{
    // -----------------------------------------------------------------------------
    // File: [Hat_Script]
    // Author: [George Barrett]
    // Contributors: [George Barrett, Ethan Cherrington]
    // Created: [07/07/25]
    // Description: [Script to make player hat fall off]
    // 
    // Unity Version: [6000.0.50f1]
    // Project: [Lost Realms]
    // 
    // Date last modified: [20/07/25]
    // Last modified by: [Ethan Cherrington]
    //
    // -----------------------------------------------------------------------------

    [SerializeField]
    private float _hatDespawnTimer;
    private float _hatDespawnTime;

    private bool _isHatDespawned;

    private Rigidbody rb;

    private CapsuleCollider _collider;

    // Hat Appearing variables
    private Vector3 _maxScale;
    private Vector3 _minScale = Vector3.zero;
    private bool _shrinkingHat;
    private bool _growingHat;
    bool _isLoweringHat;
    private Vector3 _hatAppearPosition;
    private Vector3 _hatWearingPosition;


    private void Start()
    {

        _collider = GetComponent<CapsuleCollider>();
        _collider.enabled = false;
        _maxScale = transform.localScale;
        _shrinkingHat = false;
        _growingHat = false;

    }

    private void FixedUpdate()
    {

        LowerHat();
        ShrinkHat();
        GrowHat();

        if (_hatDespawnTime > 0)
        {
            _hatDespawnTime -= Time.deltaTime;
        }
        else if (_hatDespawnTime <= 0 && rb != null)
        {
            _shrinkingHat = true;
        }
    }

    /// <summary>
    /// Hat falls off player when damaged
    /// </summary>
    public void HatFallOff()
    {
        if (rb == null)
        {
            rb = gameObject.AddComponent<Rigidbody>();
        }

        _collider.enabled = true;
        rb.AddForce(Vector3.up * 4f, ForceMode.Impulse);

        _hatDespawnTime = _hatDespawnTimer;
    }

    /// <summary>
    /// Check if hat has despawned or not
    /// </summary>
    public void CheckHatDespawn()
    {
        if (!_isHatDespawned)
        {
            DespawnHat();
        }
    }

    private void DespawnHat()
    {
        Debug.Log("Despawning Hat");

        _isLoweringHat = false;
        _shrinkingHat = false;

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
        Debug.Log("Respawning Hat");

        _collider.enabled = false;
        _isHatDespawned = false;
        gameObject.SetActive(true);
        _growingHat = true;

        _hatWearingPosition = Vector3.zero;
        _hatWearingPosition.y = 0.33f;

        _hatAppearPosition = Vector3.zero;
        _hatAppearPosition.y = 0.5f;

        transform.localPosition = _hatAppearPosition;

        Vector3 rot = Vector3.zero;
        transform.localEulerAngles = rot;
    }

    private void LowerHat()
    {

        if (_isLoweringHat)
        {

            transform.localPosition = Vector3.MoveTowards(transform.localPosition, _hatWearingPosition, 1.5f * Time.deltaTime);

        }

        if (Vector3.Distance(transform.localPosition, _hatWearingPosition) < 0.01f)
        {

            _isLoweringHat = false;

        }

    }

    void GrowHat()
    {

        if (_growingHat)
        {

            transform.localScale = Vector3.MoveTowards(transform.localScale, _maxScale, 0.02f);

        }

        if (Vector3.Distance(transform.localScale, _maxScale) < 0.01f && _growingHat == true)
        {

            _growingHat = false;
            StartCoroutine(HatLowerDelay());

        }

    }

    void ShrinkHat()
    {
        if (_shrinkingHat)
        {

            transform.localScale = Vector3.MoveTowards(transform.localScale, _minScale, 0.02f);

        }

        if (Vector3.Distance(transform.localScale, _minScale) < 0.1f && _shrinkingHat == true)
        {

            _shrinkingHat = false;
            DespawnHat();

        }

    }

    IEnumerator HatLowerDelay()
    {

        yield return new WaitForSeconds(0.35f);
        _isLoweringHat = true;

    }

}
