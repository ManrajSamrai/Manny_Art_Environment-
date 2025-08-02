using System.Collections;
using UnityEngine;

public class Main_Menu : MonoBehaviour
{
    // -----------------------------------------------------------------------------
    // File: [Main_Menu]
    // Author: [George Barrett]
    // Contributors: [George Barrett]
    // Created: [02/08/25]
    // Description: [Manager for controlling the main menu]
    // 
    // Unity Version: [6000.0.50f1]
    // Project: [Lost Realms]
    // 
    // Date last modified: [02/08/25]
    // Last modified by: [George Barrett]
    //
    // -----------------------------------------------------------------------------

    [Header("Objects")]
    [SerializeField] private GameObject _startScreen;
    [SerializeField] private GameObject _mainMenu;
    [SerializeField] private Animator _fadeAnimator;
    [SerializeField] private Animator _mainMenuAnim;

    [Header("Values")]
    [SerializeField] private float _transitionTime = 1f;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (_startScreen.gameObject.activeSelf)
        {
            if (Input.anyKey)
            {
                StartCoroutine(FadeTransition());
                StartCoroutine(MainMenuFadeIn());
            }
        }
    }

    IEnumerator FadeTransition()
    {
        _fadeAnimator.SetTrigger("Fade Menu");
        yield return new WaitForSeconds(_transitionTime);
    }

    IEnumerator MainMenuFadeIn()
    {
        _mainMenuAnim.SetTrigger("Start Fade");
        yield return new WaitForSeconds(_transitionTime);
    }
}
