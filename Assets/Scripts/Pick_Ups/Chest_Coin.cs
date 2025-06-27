using System.Collections;
using UnityEngine;

public class Chest_Coin : MonoBehaviour
{
    // -----------------------------------------------------------------------------
    // File: [Chest_Coin]
    // Author: [Ethan Cherrington]
    // Contributors: [Ethan Cherrington]
    // Created: [25/06/25]
    // Description: [Coin prefab for use with the chests, fires out a random (generally upwards) direction]
    // 
    // Unity Version: [6000.0.37f1]
    // Project: [Lost Realms]
    // 
    // Date last modified: [25/06/25]
    // Last modified by: [Ethan Cherrington]
    //
    // -----------------------------------------------------------------------------


    // Coin Spinning speed
    private float _rotationSpeed = 800f;

    // Coin Launch Parameters
    private float _xLaunchPower;
    private float _zLaunchPower;

    Rigidbody _rb;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
        _rb = GetComponent<Rigidbody>();

        LaunchCoin();

    }

    // Update is called once per frame
    void Update()
    {

        RotateCoin();

    }

    private void RotateCoin()
    {

        transform.Rotate(Vector3.right * _rotationSpeed * Time.deltaTime);

    }

    private void LaunchCoin()
    {

        _xLaunchPower = Random.Range(-2f, 2f);
        _zLaunchPower = Random.Range(-2f, 2f);

        _rb.AddForce(_xLaunchPower, 10f, _zLaunchPower, ForceMode.Impulse);
        StartCoroutine(DestroyCoin());

    }

    IEnumerator DestroyCoin()
    {
        yield return new WaitForSecondsRealtime(2f);
        Destroy(this.gameObject);
    }

}
