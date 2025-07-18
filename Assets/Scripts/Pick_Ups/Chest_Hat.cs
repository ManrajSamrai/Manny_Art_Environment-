using System.Collections;
using UnityEngine;

public class Chest_Hat : MonoBehaviour
{
    // -----------------------------------------------------------------------------
    // File: [Chest_Hat]
    // Author: [Ethan Cherrington]
    // Contributors: [Ethan Cherrington]
    // Created: [18/07/25]
    // Description: [Hat prefab for use with the chests, Hat goes up out the chest, rotating, then vanishes.]
    // 
    // Unity Version: [6000.0.37f1]
    // Project: [Lost Realms]
    // 
    // Date last modified: [18/07/25]
    // Last modified by: [Ethan Cherrington]
    //
    // -----------------------------------------------------------------------------
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    // Hat launching variables
    private Rigidbody _rb;
    private Vector3 _startPos;
    private float _goalHeight = 1.5f;
    private float _rotationSpeed;

    // Hat "Bounce Vanish" variables
    private bool _isBounceShrinking;
    private bool _hitMaxScale;
    private Vector3 _startScale;
    private Vector3 _maxScale;
    private Vector3 _minScale = Vector3.zero;

    // Player Health variables
    GameObject _Player;
    Player_Health _playerHealth;
    int _health;

    void Start()
    {

        _Player = GameObject.FindGameObjectWithTag("Player");
        _playerHealth = _Player.GetComponent<Player_Health>();

        _isBounceShrinking = false;
        _hitMaxScale = false;
        _startScale = transform.localScale;
        _maxScale = new Vector3(_startScale.x + 0.2f, _startScale.y + 0.2f, _startScale.z + 0.2f);

        _rotationSpeed = 200f;
        _startPos = transform.position;
        _rb = GetComponent<Rigidbody>();
        LaunchHat();

    }

    // Update is called once per frame
    void Update()
    {

        StopHat();
        RotateHat();

    }

    private void LaunchHat()
    {

        _rb.AddForce(0, 7.5f, 0, ForceMode.Impulse);

    }

    private void StopHat()
    {

        if (Vector3.Distance(_startPos, transform.position) >= _goalHeight)
        {

            _rb.constraints = RigidbodyConstraints.FreezePosition;

            HatBounceVanish();

        }

    }

    private void RotateHat()
    {

        transform.Rotate(Vector3.up * _rotationSpeed * Time.deltaTime);

    }

    private void HatBounceVanish()
    {

        StartCoroutine(HatBounceDelay());

        if (_isBounceShrinking)
        {

            if (!_hitMaxScale)
            {

                transform.localScale = Vector3.MoveTowards(transform.localScale, _maxScale, 2.5f * Time.deltaTime);

            }
            else
            {

                _rotationSpeed = 600f;
                transform.localScale = Vector3.MoveTowards(transform.localScale, _minScale, 2f * Time.deltaTime);

            }

        }

        if (Vector3.Distance(transform.localScale, _maxScale) < 0.1f)
        {

            _hitMaxScale = true;

        }

        if (Vector3.Distance(transform.localScale, _minScale) < 0.1f)
        {

            GivePlayerHat();
            Destroy(this.gameObject);

        }

    }

    IEnumerator HatBounceDelay()
    {

        yield return new WaitForSeconds(0.35f);
        _isBounceShrinking = true;

    }

    void GivePlayerHat()
    {

        _playerHealth.CheckHatState();

    }

}
