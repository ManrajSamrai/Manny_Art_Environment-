//using FMODUnity;
using UnityEngine;
// -----------------------------------------------------------------------------
// File: [SoundTest]
// Author: [Alex Costin]
// Contributors: [Alex Costin]
// Created: [23/06/25]
// Description: [this simple script just tests if sound works within scene]
// 
// Unity Version: [6000.0.50f1]
// Project: [Lost Realms]
// 
// Date last modified: [23/06/25]
// Last modified by: [Alex Costin]
//
// -----------------------------------------------------------------------------
public class SoundTest : MonoBehaviour
{

   [SerializeField] AudioManager audioManager;

    private void Awake()
    {
        audioManager = GameObject.Find("AudioManager").GetComponent<AudioManager>();
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //audioManager.IdleSound.Play();
    }

    // Update is called once per frame
    void Update()
    {

    }
}
