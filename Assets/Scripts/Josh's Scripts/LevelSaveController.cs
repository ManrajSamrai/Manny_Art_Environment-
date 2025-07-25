using UnityEngine;

public class LevelSaveController : MonoBehaviour
{
    
    public static void UnlockLevel(string levelName)
    {
        PlayerPrefs.SetInt($"LevelUnlocked_{levelName}", 1);
        PlayerPrefs.Save();
        Debug.Log("Level " + levelName + " has been unlocked.");
    }



    public static bool IsLevelUnlocked(string levelName)
    {
        return PlayerPrefs.GetInt($"LevelUnlocked_{levelName}", 0) == 1;
    }



}
