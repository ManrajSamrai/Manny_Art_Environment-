using UnityEngine;

public class LevelSaveController : MonoBehaviour
{
    
    public static void UnlockHat(string hatName)
    {
        PlayerPrefs.SetInt($"HatUnlocked_{hatName}", 1);
        PlayerPrefs.GetInt($"HatUnlocked_{hatName}", 0); // Ensure the key exists
        PlayerPrefs.Save();
        Debug.Log("Level " + hatName + " has been unlocked.");
    }



    public static bool IsHatUnlocked(string hatName)
    {
        return PlayerPrefs.GetInt($"HatUnlocked_{hatName}", 0) == 1;
    }



}
