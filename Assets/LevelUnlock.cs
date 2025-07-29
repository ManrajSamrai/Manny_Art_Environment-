using UnityEngine;
using UnityEngine.UI;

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

        if(LevelSaveController.IsHatUnlocked(sceneToLoad))
        {
            Debug.Log("Level already unlocked, loading scene directly.");
            ShamanLevelSelect.selectedHat = sceneToLoad; // THIS IS WHERE YOU CHANGE THE HAT THAT IS ATTACHED TO THE PLAYER
            _shamanLevelSelect.CloseMenu();
            return;
        }


        if (_coinManager.playerCoins >= price)
        {
            ShamanLevelSelect.selectedHat = sceneToLoad;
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
}
