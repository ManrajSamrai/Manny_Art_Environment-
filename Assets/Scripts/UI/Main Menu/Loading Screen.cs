// -----------------------------------------------------------------------------
// File: Loading Screen
// Author: Charlie Wargent
// Contributors: N/A
// Created: 14/7/2025
// Description: Used for loading the scene, assets, and anything needed inbetween game scenes. 
// 
// Unity Version: [6000.0.50f1 Hopefully this is the version you're on]
// Project: [Lost Realms]
// 
// Date last modified: 21/7/2025
// Last modified by: Charlie
//
// -----------------------------------------------------------------------------

using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System;
using System.Collections;
using System.Collections.Generic;
using JetBrains.Annotations;

public class LoadingScreen : MonoBehaviour
{
   // public static Singleton instance { get; private set; }
    [SerializeField] private Image _fadeinimage;
    [SerializeField] private Slider _loadingbar;

    private Rigidbody2D _rb;
    private float speed = 5.0f;

    public GameManager gamemanager;

    private Text _tipsandtricks;
    private List<string> messages = new(); 

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

        _rb = GetComponent<Rigidbody2D>();

        messages.Add("tip1");
        messages.Add("tip2");

        string FirstTip = messages[0];

        Debug.Log(FirstTip);
        
    }

    public void Fadein()
    {
        _fadeinimage.CrossFadeAlpha((float)0.5, 5.0f, false);

    }

   /* public void LoadLevel()
    {
       StartCoroutine(LoadShamanHut());
       // StartCoroutine(LoadGame());

    }   */

    private IEnumerator LoadGame()
    {
        
        yield return new WaitForSecondsRealtime(4);
    }

    private IEnumerator LoadShamanHut()
    {
        AsyncOperation HutLoad = SceneManager.LoadSceneAsync("JakeTestScene");
        while (!HutLoad.isDone)
        {
            float progress = Mathf.Clamp01(HutLoad.progress); 
            _loadingbar.value = progress;

            yield return new WaitForEndOfFrame();
        }

        if (HutLoad.isDone)
        {
            

        }
    }

    // Update is called once per frame
    private void Update()
    {
        if (_fadeinimage.isActiveAndEnabled)
        {


        }

        float Horizonalmovement = Input.GetAxis("Horizontal");
        Vector2 movement = new Vector2(Horizonalmovement, 0);
        _rb.AddForce(movement * speed);
            
    }
}
