using FMODUnity;
using LostRealms.Managers;
using UnityEngine;
public class Player_Health : MonoBehaviour
{
    // -----------------------------------------------------------------------------
    // File: [Player_Health]
    // Author: [George Barrett]
    // Contributors: [George Barrett, Alex Costin]
    // Created: [08/07/25]
    // Description: [Script to detect players lives]
    // 
    // Unity Version: [6000.0.50f1]
    // Project: [Lost Realms]
    // 
    // Date last modified: [02/08/25]
    // Last modified by: [Alex Costin]
    //
    //
    // Contribution[Alex Costion did sfx]
    // Note: Last modification was to reload the scene on player death, instead of the current teleport respawn.
    //
    // -----------------------------------------------------------------------------
        
    private Vector3 _respawnLocation;
    [SerializeField]
    private int _totalHits;
    [HideInInspector]public int _remainingHits;

    [SerializeField]
    private float _invulnerableTimer;
    private float _invulnerableTimeRemaining;

    // SFX
    [SerializeField] private StudioEventEmitter _hitSound;
    [SerializeField]
    private Hat_Script _hatScript;

    private Rigidbody_Player_Controller _playerScript;
    private Scene_Manager _sceneManager;



    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

        _sceneManager = GameObject.Find("SaveSystem").GetComponent<Scene_Manager>();

        Vector3 _startPos = transform.position;
        _respawnLocation = _startPos;

        _playerScript = GetComponent<Rigidbody_Player_Controller>();

        _remainingHits = _totalHits;

        if(_hatScript == null)
        {
            _hatScript = GetComponentInChildren<Hat_Script>();
        }

    }
    
    private void FixedUpdate()
    {
        if(_invulnerableTimeRemaining > 0)
        {
            _invulnerableTimeRemaining -= Time.deltaTime;
        }
    }

    /// <summary>
    /// Public funtion to register when the player takes damage
    /// </summary>
    public void PlayerTakeDamage()
    {
        if(_invulnerableTimeRemaining <= 0)
        {

            _remainingHits--;
            CheckPlayerHits();
            InvulnerableTimerReset();
            PlayHitSound();
        }                
    }

    private void CheckPlayerHits()
    {
        if (_remainingHits <= 0)
        {
            _sceneManager.RestartLevel(gameObject);

            // PlayerRespawn();
        }
        else
        {
            if(_hatScript != null)
            {
                _hatScript.HatFallOff();
            }
        }
    }

    private void PlayerRespawn()
    {
        _remainingHits = _totalHits;
        // TODO: Work out how to respawn player
         _playerScript.Respawn(_respawnLocation);
        if(_hatScript != null)
        {
            _hatScript.CheckHatDespawn();
            _hatScript.RespawnHat();
        }

    }

    private void InvulnerableTimerReset()
    {
        _invulnerableTimeRemaining = _invulnerableTimer;
    }

    /// <summary>
    /// Checks current state of hat
    /// </summary>
    /// <returns> Returns true if collected, false if ignored </returns>
    public bool CheckHatState() 
    {
        if(_remainingHits == 1)
        {
            _hatScript.CheckHatDespawn();
            _hatScript.RespawnHat();
            _remainingHits = _totalHits;
            return true;
        }
        else
        {
            return false;
        }
    }

    void PlayHitSound() 
    {
        if (_hitSound == null) { return; }
        _hitSound.Play();
    
    }
}
