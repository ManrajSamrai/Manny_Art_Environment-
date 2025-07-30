using FMODUnity;
using System.Collections;
using UnityEngine;
using UnityEngine.VFX;

public class Chest_Script : MonoBehaviour
{
    // -----------------------------------------------------------------------------
    // File: [Chest_Script]
    // Author: [Ethan Cherrington]
    // Contributors: [Ethan Cherrington, Alex Costin] 
    // Created: [27/06/25]
    // Description: [Responsible for the chest that shoots out coins, dispenses a hat instead if the player has no hat.]
    // 
    // Unity Version: [6000.0.50f1]
    // Project: [Lost Realms]
    // 
    // Date last modified: [25/07/25] 
    // Last modified by: [Ethan Cherrington, Alex Costin] 
    // 
    // Contribution: [Alex Costin did sfx] 
    //
    // -----------------------------------------------------------------------------

    [SerializeField] public int numberOfCoins;
    [SerializeField] GameObject _chestCoin;


    private HingeJoint _hinge;
    // StudioEventEmitter _openSound,_collectSoundEmitter;

    private float _coinSpawnDelay = 0.15f;
    private bool _hasChestOpened;

    //Shaking Parameters
    private float _shakeDuration = 2f;
    [HideInInspector] public AnimationCurve curve;
    Vector3 _startingPosition;
    private float _shakeTimer = 0f;
    private float _shakeStrength = 0f;

    // Coin Manager Variables
    Coin_Manager _coinManager;

    // Raycast variables
    LayerMask _layerMask;
    Transform _raycastHitTransform;
    float _targetDistanceToGround = 0.75f;

    // Giving the player a hat variables
    [SerializeField] GameObject _hatPrefab;
    Player_Health _playerHealth;
    private int _health;
    [SerializeField] private VisualEffect _collectionEffect;



    // sfx
    ChestSoundsStore _soundStore;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

        _layerMask = LayerMask.GetMask("Default");
        SetChestHeight();
        _startingPosition = transform.localPosition;
        _soundStore = GetComponent<ChestSoundsStore>();
        GameObject coinManager = GameObject.FindGameObjectWithTag("Coin Manager");
        _coinManager = coinManager.GetComponent<Coin_Manager>();

        _hasChestOpened = false;
        _hinge = GetComponent<HingeJoint>();
        _hinge.useLimits = true;
        if (_collectionEffect != null) _collectionEffect.Stop();
    }

    private void OnTriggerEnter(Collider collision)
    {

        if (collision.gameObject.CompareTag("Player"))
        {
            EnableShakeSound();
            if (!_hasChestOpened)
            {

                _playerHealth = collision.GetComponent<Player_Health>();

                if (_playerHealth != null)
                {

                    _health = _playerHealth._remainingHits;

                }

                StartCoroutine(Shaking());

                _hasChestOpened = true;
            }

        }

    }

    IEnumerator SpawnCoins(int _coins, float _delay)
    {

        _hinge.limits = new JointLimits { min = -90, max = -180 };

        for (int i = 0; i < _coins; i++)
        {

            Instantiate(_chestCoin, transform.position, Quaternion.identity);
            _coinManager.CoinCollected();
            _soundStore.PlayCoinSound();
            yield return new WaitForSeconds(_delay);

        }

    }

    IEnumerator SpawnHat(float _delay)
    {

        _hinge.limits = new JointLimits { min = -90, max = -180 };

        for (int i = 0; i < 1; i++)
        {

            Instantiate(_hatPrefab, transform.position, Quaternion.identity);
            _soundStore.PlayHatSound();
            yield return new WaitForSeconds(_delay);

        }

    }

    private IEnumerator Shaking()
    {
        while (_shakeTimer < _shakeDuration)
        {

            _shakeTimer += Time.deltaTime;
            _shakeStrength = curve.Evaluate(_shakeTimer / _shakeDuration);
            transform.localPosition = _startingPosition + Random.insideUnitSphere * _shakeStrength;

            yield return null;
        }

        transform.localPosition = _startingPosition;


        yield return new WaitForSeconds(0.75f);

        _soundStore.ShakeSound.Stop();
        _soundStore.PlayOpenSound();

        if (_health == 1)
        {

            StartCoroutine(SpawnHat(0.1f));

        }
        else
        {

            StartCoroutine(SpawnCoins(numberOfCoins, _coinSpawnDelay));

        }
        if (_collectionEffect != null) _collectionEffect.Play();
    }

    void SetChestHeight()
    {
        RaycastHit hit;
        if (Physics.Raycast(transform.position, transform.TransformDirection(Vector3.down), out hit, 7.5f, _layerMask))
        {

            _raycastHitTransform = hit.transform;
            transform.position = new Vector3(transform.position.x, _raycastHitTransform.position.y + _targetDistanceToGround, transform.position.z);

        }
        else
        {

        }

    }

    private void Update()
    {
        Debug.DrawRay(transform.position, transform.TransformDirection(Vector3.down) * 100f, Color.yellow);
    }



    // check to make sure that te chest has not already opened 
    void EnableShakeSound()
    {
        if (_hasChestOpened == false)
        {

            _soundStore.PlayShakeSound();
            return;

        }
        _soundStore.ShakeSound.Stop();

    }

}
