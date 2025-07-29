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
        string hatToLoad = ShamanLevelSelect.selectedHat;
        int index = _shamanLevelSelect.HatToLoad.FindIndex(h => h.name == hatToLoad);
        int price = _shamanLevelSelect.hatPrices[index];


        _coinManager.playerCoins -= price;

        LevelSaveController.UnlockHat(hatToLoad);

        _shamanLevelSelect.CloseAYSMenu();
        _shamanLevelSelect.OpenMenu();


    }

}
