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
// Date last modified: 14/7/2025
// Last modified by: Charlie
//
// -----------------------------------------------------------------------------

using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System;
using System.Collections;


public class LoadingScreen : MonoBehaviour
{
   // public static Singleton instance { get; private set; }
    [SerializeField] private Image _fadeinimage;

    private Text _tipsandtricks;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    private IEnumerator LoadGame()
    {


        yield return new WaitForSecondsRealtime(4);
    }

    private IEnumerator LoadShamanHut()
    {
        AsyncOperation HutLoad = SceneManager.LoadSceneAsync("");
        while (!HutLoad.isDone)
        {


            yield return null;
        }

    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
