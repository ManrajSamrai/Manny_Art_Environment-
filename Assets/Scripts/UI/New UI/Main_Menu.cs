using System.Collections;
using LostRealms.Managers;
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
    // Date last modified: [03/08/25]
    // Last modified by: [George Barrett]
    //
    // -----------------------------------------------------------------------------

    [Header("Objects")]
    [SerializeField] private GameObject _startScreen;
    [SerializeField] private GameObject _mainMenu;
    [SerializeField] private GameObject _settingsScreen;
    [SerializeField] private Scene_Manager _sceneManager;
    private Animator _animator;

    [Header("Values")]
    [SerializeField] private float _transitionTime = 1f;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _animator = GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        if (_startScreen.gameObject.activeSelf)
        {
            if (Input.anyKey)
            {
                _animator.SetTrigger("Start Trigger");
            }
        }

        if (_settingsScreen.gameObject.activeSelf)
        {
            if (Input.GetButtonDown("Button East"))
            {
                Debug.Log("BBBBBBBBBBBBBBBBB");
            }
        }
    }

    public void NewGame(string _cutSceneName)
    {
        _sceneManager.LoadLevel(_cutSceneName, gameObject);
    }

    public void ContinueGame()
    {

    }

    public void Settings()
    {
        _settingsScreen.SetActive(true);
        _mainMenu.SetActive(false);
    }

    public void SettingsReturn()
    {
        _mainMenu.SetActive(true);
        _settingsScreen.SetActive(false);
    }

    public void ExitGame()
    {

    }
}
