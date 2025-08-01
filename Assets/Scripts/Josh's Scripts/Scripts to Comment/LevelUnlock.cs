using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class LevelUnlock : MonoBehaviour
{
    

    [Header("Scene Name")]
    public string sceneToLoad;

    [Header("Cost to unlock level")]
    [Range(0,10)] public int price = 0;

    private Button _button;
    private ShamanLevelSelect _shamanLevelSelect;
    private Coin_Manager _coinManager;

    public Text priceText; // Assign in prefab to show coin price



    void Start()
    {
        _button = GetComponent<Button>();
        _shamanLevelSelect = FindObjectOfType<ShamanLevelSelect>();
        _coinManager = FindObjectOfType<Coin_Manager>();

        if (priceText != null)
            priceText.text = price.ToString();

        if (_button != null)
        {
            _button.onClick.AddListener(OnClick);
        }

        if (LevelSaveController.IsHatUnlocked(sceneToLoad) && priceText != null)
        {
            priceText.text = "Unlocked";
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
