using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ShamanLevelSelect : MonoBehaviour
{
    [Header("List of Hats to Load!")]
    public List<GameObject> HatToLoad = new List<GameObject>();

    [Header("Prices for each Hat")]
    public List<int> hatPrices = new List<int>();

    [Header("UI")]
    public GameObject menuPanel;
    public GameObject levelButtonPrefab;
    public Transform buttonContainer;

    public static string selectedHat; // THIS IS THE TELEPORT SCENE NAME / REFERENCE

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
    // this is to refresh

    private void GenerateButtons()
    {
        // Clear existing buttons
        foreach (Transform child in buttonContainer)
        {
            Destroy(child.gameObject);
        }

        for (int i = 0; i < HatToLoad.Count; i++)
        {
            GameObject buttonObject = Instantiate(levelButtonPrefab, buttonContainer);

            Text buttonText = buttonObject.GetComponentInChildren<Text>();
            buttonText.text = HatToLoad[i].name;

            LevelUnlock buttonScript = buttonObject.GetComponent<LevelUnlock>();
            if (buttonScript != null)
            {
                buttonScript.sceneToLoad = HatToLoad[i].name;

                // Safely assign price or default to 0
                if (hatPrices != null && i < hatPrices.Count)
                    buttonScript.price = hatPrices[i];
                else
                    buttonScript.price = 0;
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
