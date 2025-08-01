// -----------------------------------------------------------------------------
// File: Level Unlock
// Author: Joshua Byrne
// Contributors: [Everyone who's made modifications to this script]
//
// - Josh Byrne
//
//
// Created: 01/08/2025
//
// Description: This script is attached to the Hat buttons on the clothing store UI. Checking if the player has enough coins to unlock the level. and if so, it will unlock the level and change the player's hat to the selected one.
// if not enough coins, it will show a message saying "Not enough coins".
// 
// Unity Version: [6000.0.50f1 Hopefully this is the version you're on]
// Project: [Lost Realms]
// 
// Date last modified: [The date the last changes were made to this script, again in DD/MM/YY format]
//  01/08/2025 
//  
//
//
// Last modified by: [If you're the last person to modify this script, put your name here and update the date above.]
//
// - Josh

using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class LevelUnlock : MonoBehaviour
{
    

    [Header("Scene Name")]
    public string sceneToLoad; // The name of the HAT to load when the level is unlocked. This should match the scene name in Unity.

    [Header("Cost to unlock level")]
    [Range(0,10)] public int price = 0; // The cost to unlock the level, set in the inspector. This should be a value between 0 and 10.

    private Button _button; // Reference to the Button component on this GameObject
    private ShamanLevelSelect _shamanLevelSelect; // Reference to the ShamanLevelSelect script, which handles the level selection UI
    private Coin_Manager _coinManager; // Reference to the Coin_Manager script, which manages the player's coins

    public Text priceText; // Assign in prefab to show coin price



    //
    //
    //                Start Function               
    //
    //
    // We find the Button component on this GameObject and assign it to _button.
    // We also find the ShamanLevelSelect and Coin_Manager scripts in the scene.
    // And if the button isnt null we add a listener to the button's onClick event.
    // If the priceText is assigned, we set its text to the price value.
    // If the level is already unlocked, we change the priceText to "Unlocked".
    //

    void Start()
    {
        _button = GetComponent<Button>(); // Get the Button component attached to this GameObject
        _shamanLevelSelect = FindObjectOfType<ShamanLevelSelect>(); // Find the ShamanLevelSelect script in the scene
        _coinManager = FindObjectOfType<Coin_Manager>(); // Find the Coin_Manager script in the scene

        if (priceText != null)
            priceText.text = price.ToString(); // Set the price text to the price value as a string

        if (_button != null)
        {
            _button.onClick.AddListener(OnClick); // Add a listener to the button's onClick event
        }

        if (LevelSaveController.IsHatUnlocked(sceneToLoad) && priceText != null) // Check if the level is already unlocked
        {
            priceText.text = "Unlocked"; // If the level is already unlocked, change the price text to "Unlocked"
        }
        
    }

    void OnClick()
    {
        if (_coinManager == null || _shamanLevelSelect == null)
            return;

        if (LevelSaveController.IsHatUnlocked(sceneToLoad))
        {
            Debug.Log("Level already unlocked, changing hat immediately.");

            // Set selected hat
            ShamanLevelSelect.selectedHat = sceneToLoad;

            // Save to PlayerPrefs
            PlayerPrefs.SetString("EquippedHat", sceneToLoad);
            PlayerPrefs.Save();

            // Replace the hat visually
            ReplaceHatBaseWithSelectedHat();
            

            _shamanLevelSelect.CloseMenu();
            return;
        }

        if (_coinManager.playerCoins >= price)
        {
            ShamanLevelSelect.selectedHat = sceneToLoad;

            _shamanLevelSelect.currentHatToUnlock = this;

            _shamanLevelSelect.CloseMenu();
            _shamanLevelSelect.OpenAYSMenu();
            // Here you can later deduct coins when player confirms
        }
        else
        {
            Debug.Log("Not enough coins to unlock this level!");
            // TODO: Show UI message "Not enough coins"
        }
    }

    
    private void ReplaceHatBaseWithSelectedHat()
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player == null)
        {
            Debug.LogWarning("Player not found in the scene.");
            return;
        }

        Transform hatBase = player.transform.Find("Hat Base");
        if (hatBase == null)
        {
            Debug.LogWarning("Hat Base not found under the player.");
            return;
        }

        string hatToLoad = ShamanLevelSelect.selectedHat;
        int index = _shamanLevelSelect.HatToLoad.FindIndex(h => h.name == hatToLoad);
        if (index < 0)
        {
            Debug.LogWarning("Selected hat prefab not found in HatToLoad list.");
            return;
        }
        GameObject hatPrefab = _shamanLevelSelect.HatToLoad[index];

        // Destroy any existing hat children under Hat Base (optional, to avoid stacking hats)
        foreach (Transform child in hatBase)
        {
            GameObject.Destroy(child.gameObject);
        }

        // Instantiate the new hat as a child of Hat Base
        GameObject newHat = Instantiate(hatPrefab, hatBase);

        // Reset local position/rotation
        newHat.transform.localPosition = Vector3.zero;
        newHat.transform.localRotation = Quaternion.identity;

        // Compensate for parent scale
        Vector3 parentScale = hatBase.lossyScale;
        Vector3 desiredScale = hatPrefab.transform.localScale;
        newHat.transform.localScale = new Vector3(
            desiredScale.x / parentScale.x,
            desiredScale.y / parentScale.y,
            desiredScale.z / parentScale.z
        );

        // Let the Hat_Script handle positioning and animation
        Hat_Script hatScript = newHat.GetComponent<Hat_Script>();
        if (hatScript != null)
        {
            hatScript.RespawnHat();
        }
    }

    public void MarkAsUnlocked()
    {
        priceText.text = "Unlocked";
    }
}
