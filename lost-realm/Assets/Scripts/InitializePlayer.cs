using UnityEngine;
using GameVariables;

public class InitializePlayer : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        PlayerData Data = gameObject.AddComponent<PlayerData>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
