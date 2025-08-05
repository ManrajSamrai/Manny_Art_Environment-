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
// Date last modified: 29/7/2025
// Last modified by: Charlie
//
// -----------------------------------------------------------------------------

using System.Collections;
using UnityEditorInternal;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEditor.Animations;

public class MainMenu : MonoBehaviour
{
    public GameObject titlescreen;
    [SerializeField] private Image _titlescreentext;
    [SerializeField] private Image _titlescreentitle;
    public Animator _mainuifadein;
    private float fadetime = 2.0f;
    private YieldInstruction fadeInstruction = new YieldInstruction();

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
            yield return new WaitForSeconds(1.0f); // Wait for the fade animation to finish
            titlescreen.SetActive(false);
        }
    
    }

    private void Update()
    {
        if(titlescreen.gameObject.activeSelf)
        {
            if(Input.anyKey)
            {
                StartCoroutine(FadeOut());
            }
        }
    }
}
