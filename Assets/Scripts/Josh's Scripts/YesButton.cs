using UnityEngine;

public class YesButton : MonoBehaviour
{

    private Coin_Manager _coinManager;
    private ShamanLevelSelect _shamanLevelSelect;

    private void Start()
    {
        _coinManager = FindObjectOfType<Coin_Manager>();
        _shamanLevelSelect = FindObjectOfType<ShamanLevelSelect>();
    }


    public void OnYesPress()
    {
        string sceneToLoad = ShamanLevelSelect.selectedScene;
        int index = _shamanLevelSelect.scenesToLoad.IndexOf(sceneToLoad);
        int price = _shamanLevelSelect.scenePrices[index];


        _coinManager.playerCoins -= price;

        LevelSaveController.UnlockLevel(sceneToLoad);

        _shamanLevelSelect.CloseAYSMenu();
        _shamanLevelSelect.OpenMenu();


    }

}
