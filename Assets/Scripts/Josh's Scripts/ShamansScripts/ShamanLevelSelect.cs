using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ShamanLevelSelect : MonoBehaviour
{
    [Header("List of Scenes to Load!")]
    public List<string> scenesToLoad = new List<string>();

    [Header("UI")]
    public GameObject menuPanel;
    public GameObject levelButtonPrefab;
    public Transform buttonContainer;

    public static string selectedScene; // THIS IS THE TELEPORT SCENE NAME / REFERENCE

    private LevelSelect_Menu levelSelectMenu;

    public bool isMenuOpen = false;
    public bool isAYSMenuOpen = false;

    private void Start()
    {
        levelSelectMenu = FindObjectOfType<LevelSelect_Menu>();
        menuPanel.SetActive(true);
        GenerateButtons();
    }

    private void Update()
    {
        if (isMenuOpen && Input.GetKeyDown(KeyCode.Escape))
        {
            CloseMenu();
        }
    }

    private void GenerateButtons()
    {
        // Clear existing buttons
        foreach (Transform child in buttonContainer)
        {
            Destroy(child.gameObject);
        }

        // Generate a button for each scene
        foreach (string scene in scenesToLoad)
        {
            GameObject buttonObject = Instantiate(levelButtonPrefab, buttonContainer);

            Text buttonText = buttonObject.GetComponentInChildren<Text>();
            buttonText.text = scene;

            LevelUnlock buttonScript = buttonObject.GetComponent<LevelUnlock>();
            if (buttonScript != null)
            {
                buttonScript.sceneToLoad = scene; // Set the scene name for the button
            }

        }
    }

    public void OpenMenu()
    {
        levelSelectMenu.OpenLevelSelectMenu();
        isMenuOpen = true;
    }

    public void CloseMenu()
    {
        levelSelectMenu.CloseMenu();
        isMenuOpen = false;
    }

    public void OpenAYSMenu()
    {
        levelSelectMenu.OpenLevelSelectMenuAYS();
        isAYSMenuOpen = true;
    }

    public void CloseAYSMenu()
    {
        levelSelectMenu.CloseMenuAYS();
        isAYSMenuOpen = false;
    }
}
