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

    public static string selectedScene;

    private LevelSelect_Menu levelSelectMenu;

    public bool isMenuOpen = false;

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
        foreach (Transform child in buttonContainer)
        {
            Destroy(child.gameObject);
        }

        foreach (string scene in scenesToLoad)
        {
            GameObject buttonObject = Instantiate(levelButtonPrefab, buttonContainer);

            Text buttonText = buttonObject.GetComponentInChildren<Text>();
            buttonText.text = scene; // Show the scene name on the button

            string sceneName = scene; //  Local copy

            buttonObject.GetComponent<Button>().onClick.AddListener(() =>
            {
                selectedScene = sceneName;
                Debug.Log("Selected Scene: " + selectedScene);
                CloseMenu();
            });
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
}
