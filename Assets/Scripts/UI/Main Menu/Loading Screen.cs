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
// Date last modified: 30/7/2025
// Last modified by: Charlie
//
// -----------------------------------------------------------------------------

using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System;
using System.Collections;
using System.Collections.Generic;

public class LoadingScreen : MonoBehaviour
{
    // public static Singleton instance { get; private set; }
    [SerializeField] Animator _loadingbar;
    [SerializeField] Image _fadeinimage;


    public GameManager gamemanager;
    private bool _isLoading = false;

    [SerializeField] private Text[] _tipsandtricks;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    public void LoadLevel()
    {
       StartCoroutine(LoadShamanHut());
       // StartCoroutine(LoadGame());

    }   

    private IEnumerator LoadGame()
    {
        
        yield return new WaitForSecondsRealtime(4);
    }

    private IEnumerator LoadShamanHut()
    {
        _loadingbar.SetTrigger("Loading");

        AsyncOperation HutLoad = SceneManager.LoadSceneAsync("Level_Select_Screen");
        while (!HutLoad.isDone)
        {
            foreach (Text uitext in _tipsandtricks)
            {

            }
            

            yield return new WaitForEndOfFrame();
        }
    }

    // Update is called once per frame
    private void Update()
    {
        if (_fadeinimage.isActiveAndEnabled && !_isLoading)
        {
            _isLoading = true;
            LoadLevel();

        }

    }
}
