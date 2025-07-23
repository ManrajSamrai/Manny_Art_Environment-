using System.Collections.Generic;
using LostRealms.Managers;
using NUnit.Framework;
using Unity.VisualScripting;
using UnityEditor.SearchService;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class UI_Manager : MonoBehaviour
{
    // -----------------------------------------------------------------------------
    // File: [UI_Manager]
    // Author: [George Barrett]
    // Contributors: [George Barrett]
    // Created: [18/07/25]
    // Description: [Manager for controlling all UI]
    // 
    // Unity Version: [6000.0.50f1]
    // Project: [Lost Realms]
    // 
    // Date last modified: [23/07/25]
    // Last modified by: [George Barrett]
    //
    // -----------------------------------------------------------------------------

    private EventSystem _eventSystem;
    private Scene_Manager _sceneManager;

    private GameObject _mainMenu;
    private GameObject _settings;

    private List<GameObject> _menus = new List<GameObject>();

    public static UI_Manager instance { get; private set; }

    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
        }
        else
        {
            instance = this;
        }
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //DontDestroyOnLoad(this.gameObject);

        _sceneManager = GameObject.Find("SaveSystem").GetComponent<Scene_Manager>();


        _eventSystem = EventSystem.current;

        _mainMenu = gameObject.transform.Find("Main Menu").gameObject;
        _settings = gameObject.transform.Find("Settings Menu").gameObject;

        _menus.Add(_mainMenu);
        _menus.Add(_settings);

        MainMenuSelected();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void ChangeMenus()
    {
        foreach (var menu in _menus)
        {
            menu.SetActive(false);
        }
    }

    public void MainMenuSelected()
    {
        ChangeMenus();
        _mainMenu.SetActive(true);

        Button _firstButton = _mainMenu.transform.GetComponentInChildren<Button>();
        EventSystem.current.SetSelectedGameObject(_firstButton.gameObject);
    }

    public void SettingsSelected()
    {
        ChangeMenus();
        _settings.SetActive(true);

        Button _firstButton = _settings.transform.GetComponentInChildren<Button>();
        EventSystem.current.SetSelectedGameObject( _firstButton.gameObject);
    }

    public void NewGameSelected()
    {
     //   _sceneManager.LoadLevel("Level_Select_Scene", gameObject);
        Debug.Log("PLAYS CUTSCENE");
    }
}
