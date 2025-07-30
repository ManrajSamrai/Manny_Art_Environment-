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
        _shamanLevelSelect.currentHatToUnlock.MarkAsUnlocked();

        _shamanLevelSelect.CloseAYSMenu();
        _shamanLevelSelect.OpenMenu();

        ReplaceHatBaseWithSelectedHat();
        




    }

    public void ReplaceHatBaseWithSelectedHat()
    {
        // 1. Find the player GameObject
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player == null)
        {
            Debug.LogWarning("Player not found in the scene.");
            return;
        }

        // 2. Find the "Hat Base" child under the player
        Transform hatBase = player.transform.Find("Hat Base");
        if (hatBase == null)
        {
            Debug.LogWarning("Hat Base not found under the player.");
            return;
        }

        // 3. Get the selected hat prefab
        string hatToLoad = ShamanLevelSelect.selectedHat;
        int index = _shamanLevelSelect.HatToLoad.FindIndex(h => h.name == hatToLoad);
        if (index < 0)
        {
            Debug.LogWarning("Selected hat prefab not found in HatToLoad list.");
            return;
        }
        GameObject hatPrefab = _shamanLevelSelect.HatToLoad[index];

        // 4. Destroy any existing hat children under Hat Base (optional, to avoid stacking hats)
        foreach (Transform child in hatBase)
        {
            GameObject.Destroy(child.gameObject);
        }

        // 5. Instantiate the new hat as a child of Hat Base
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
}
