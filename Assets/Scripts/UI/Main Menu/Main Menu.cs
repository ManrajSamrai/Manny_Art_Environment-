// -----------------------------------------------------------------------------
// File: Main Menu Manager
// Author: Charlie Wargent
// Contributors: N/A
// Created: 8/7/2025
// Description: Used to store the different states in the menu such as starting the game, quitting, etc.
// 
// Unity Version: [6000.0.50f1 Hopefully this is the version you're on]
// Project: [Lost Realms]
// 
// Date last modified: 2/7/2025
// Last modified by: Charlie
//
// -----------------------------------------------------------------------------

using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;


public class MainMenu : MonoBehaviour
{
    public GameObject titlescreen;
    [SerializeField] private Image _titlescreentext;
    [SerializeField] private Image _titlescreentitle;
    public Animator _mainuifadein;
    private float fadetime = 2.0f;
    private YieldInstruction fadeInstruction = new YieldInstruction();

    private bool _isfading = false;

    void Start()
    {
 
    }

    public void GameStart()
    {
        
    }

    public void GameQuit()
    {
        Application.Quit();
    }

    private IEnumerator FadeOut()
    {
        float elapsedtime = 0.0f;
        Color colour = _titlescreentext.color;
        Color color = _titlescreentitle.color;

        while (elapsedtime < fadetime)
        {
            yield return fadeInstruction;
            elapsedtime += Time.deltaTime;
            colour.a = 1.0f - Mathf.Clamp01(elapsedtime / fadetime);
            _titlescreentext.color = colour;
            _titlescreentitle.color = colour;
        }

        if (elapsedtime > fadetime)
        {
            _mainuifadein.SetTrigger("Start");
            yield return new WaitForSeconds(1.0f); // Avoids showing the empty background scene for a few frames
            titlescreen.SetActive(false);
        }
    }

    private void Update()
    {
        if(!_isfading && titlescreen.gameObject.activeSelf)
        {
            if(Input.anyKey)
            {
                _isfading = true;
                StartCoroutine(FadeOut());
            }
        }

    }
}
